using Api_Internal_Agent.Common.Data;
using Api_Internal_Agent.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using System.ComponentModel;

namespace Api_Internal_Agent.Common.AI.AITools;

public sealed class SearchServicesTool(ApplicationDbContext db) : IAgentTool
{
    public IEnumerable<AITool> GetTools() =>
    [
        AIFunctionFactory.Create(SearchServicesAsync)
    ];

    [Description("البحث عن الخدمات المتاحة وأسعارها وأكوادها باستخدام كلمة مفتاحية بالعربية أو الإنجليزية أو فئة الخدمة أو الكود، أو تركها فارغة لعرض عينة من الخدمات النشطة.")]
    public async Task<string> SearchServicesAsync(
        [Description("كلمة البحث بالعربي أو الإنجليزي مثل: تكييف، AC، تنظيف، cleaning، كهرباء، برمجة (اختياري)")] string? keyword = null,
        CancellationToken cancellationToken = default)
    {
        var baseQuery = db.Services
            .AsNoTracking()
            .Where(s => s.IsActive);

        if (string.IsNullOrWhiteSpace(keyword))
        {
            var totalCount = await baseQuery.CountAsync(cancellationToken);
            var sampleServices = await baseQuery
                .OrderBy(s => s.Code)
                .Take(15)
                .ToListAsync(cancellationToken);

            var categories = await baseQuery
                .Select(s => s.Category)
                .Distinct()
                .ToListAsync(cancellationToken);

            var formattedList = FormatServices(sampleServices);
            return $"""
                إجمالي الخدمات النشطة: {totalCount} (معروض أول {sampleServices.Count} خدمات).
                التصنيفات المتاحة: {string.Join("، ", categories)}.
                {formattedList}
                """;
        }

        var normalized = keyword.Trim();
        var pattern = $"%{normalized}%";

        var matches = await baseQuery
            .Where(s => EF.Functions.Like(s.Code, pattern) ||
                        EF.Functions.Like(s.NameAr, pattern) ||
                        EF.Functions.Like(s.NameEn, pattern) ||
                        EF.Functions.Like(s.Category, pattern))
            .OrderBy(s => s.Code)
            .Take(20)
            .ToListAsync(cancellationToken);

        if (matches.Count == 0)
        {
            var allCategories = await baseQuery
                .Select(s => s.Category)
                .Distinct()
                .ToListAsync(cancellationToken);

            return $"لا توجد خدمات مطابقة لـ '{normalized}'. التصنيفات المتاحة حالياً: {string.Join("، ", allCategories)}.";
        }

        return FormatServices(matches);
    }

    private static string FormatServices(IEnumerable<dynamic> services) =>
        string.Join("\n", services.Select(s =>
            $"- الكود: {s.Code} | الخدمة (عربي): {s.NameAr} | Service (EN): {s.NameEn} | الفئة: {s.Category} | السعر: {s.Price} جنيه"));
}
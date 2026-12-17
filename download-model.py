import os



from huggingface_hub import hf_hub_download

file_path = hf_hub_download(
    repo_id="bartowski/Qwen2.5-7B-Instruct-GGUF",
    filename="Qwen2.5-7B-Instruct-Q4_K_M.gguf",
    local_dir=r"./qwen-model",
)
print("Downloaded to:", file_path)
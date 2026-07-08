namespace JwtAuth.Models;

public class FileItem
{
    public string Name { get; set; } = string.Empty;
    public DateTime CreationTime { get; set; }
    public double Length { get; set; }
    public string DisplaySize
    {
        get
        {
            double size = Length;
            string[] units = ["字节", "KB", "MB", "GB", "TB"];
            int unit = 0;
            while (size >= 1024 && unit < units.Length - 1)
            {
                size /= 1024;
                unit++;
            }
            return $"{size:0.##} {units[unit]}";
        }
    }
}

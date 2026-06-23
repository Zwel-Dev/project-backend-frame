namespace EpicWorld.Domain.Models
{
  public class AwsSettings
  {
    public string AccessKey { get; set; }
    public string SecretKey { get; set; }
    public string Region { get; set; }
    public SesSettings SES { get; set; }
    public AwsS3Settings S3 { get; set; }
  }

  public class SesSettings
  {
    public string FromEmailAddress { get; set; }
    public string BccEmailAddress { get; set; }
    public string RegisterAlertBccEmailAddress { get; set; }
  }

  public class AwsS3Settings
  {
    public string BucketName { get; set; }
    /// <summary>Folder prefix for all stored objects, e.g. "Dev/smart-frame". Leave empty for bucket root.</summary>
    public string KeyPrefix { get; set; } = "";
    public int PresignedUrlExpiryMinutes { get; set; } = 60;
  }
}

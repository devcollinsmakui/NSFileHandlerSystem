using System;
using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Transfer;

namespace NSFileHandler.StorageProviders;
/// <summary>
///Handles AWS S3 storage provider
/// </summary>
public class AwsS3StorageProvider
{
  /// <summary>
  /// gets or sets AWS Access key
  /// </summary>
  public string AccessKey { get; set; }
  /// <summary>
  /// gets or sets AWS secret key
  /// </summary>
  public string SecretKey { get; set; }
  /// <summary>
  /// gets or sets RegionEndpoint.
  /// </summary>
  public RegionEndpoint? RegionEndpoint { get; set; }

  public AwsS3StorageProvider(string accessKey, string secretKey, RegionEndpoint regionEndpoint)
  {
    AccessKey = accessKey;
    SecretKey = secretKey;
    RegionEndpoint = regionEndpoint;
  }
  /// <summary>
  /// Uploads to AWS storage provider.
  /// </summary>
  /// <param name="localFilePath">path of the file to be uploaded</param>
  /// <param name="fileName">name of the file to be uploaded</param>
  /// <param name="bucketName">directory/bucket to which the file will be stored</param>
  /// <returns>awaitable Task</returns>
  public async Task UploadToAwsS3(string localFilePath, string fileName, string bucketName)
  {
    try
    {
      var credentials = new BasicAWSCredentials(AccessKey, SecretKey);
      var client = new AmazonS3Client(credentials, RegionEndpoint);

      TransferUtility transferUtility = new TransferUtility(client);
      await transferUtility.UploadAsync(localFilePath, fileName, bucketName);
    }
    catch (Exception)
    {
      throw;
    }
  }
}
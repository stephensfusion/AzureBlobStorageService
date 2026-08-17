using System.Reflection.Metadata;
using Azure.Storage.Blobs;
using AzureBlobStorage.Core.Implementation;
using AzureBlobStorage.Core.Model;
using Microsoft.VisualBasic;
using Moq;

namespace AzureBlobStorage.Tests.UnitTests;

public class AzureBlobStorageProviderUnitTests (AzureBlobStorageProvider _service)
{

    [Fact]
    public async Task UploadAsync_ValidInputs_ShouldUploadSuccessfully()
    {
        string path = "documents/report.pdf";
        using Stream pdfStream = File.OpenRead(path);
    

       var exception = await Record.ExceptionAsync(() => _service.UploadAsync(path, pdfStream, new Filemetadata
       {
           FileName = "report.pdf",
           FileType = "application/pdf",
           FileSize = 582394,
           DateCreated = DateTime.Now
       }) );
        Assert.Null(exception);
    }
    //Uploading empty path
    
    [Fact]
    public async Task UploadAsync_EmptyPath_ShouldThrowArgumentException()
    {
        //
        Exception exception = await Record.ExceptionAsync(() => _service.UploadAsync("", new MemoryStream(), new Filemetadata()));
        Assert.NotNull(exception);
       await Assert.ThrowsAsync<ArgumentException>(()=>_service.UploadAsync("", new MemoryStream(), new Filemetadata()));
    }
    [Fact]
    public async Task UploadAsync_InValidInputsNullStream_ShouldThrowArgumentExcetion()
    {
        var exception = await Record.ExceptionAsync(() => _service.UploadAsync("file.txt", null, new Filemetadata()));
        Assert.NotNull(exception);
    }
    [Fact]
    public async Task UploadAsync_InValidInputsNullToken_ShouldThrowArgumentExcetion()
    {
        var exception = await Record.ExceptionAsync(() => _service.UploadAsync("file.txt", new MemoryStream(), null));
        Assert.NotNull(exception);
    }

    [Fact]
    public async Task DownloadAsync_ValidStream_Returns_TheStream()
    {
        string path = "documents/report.pdf";
        using Stream pdfStream = File.OpenRead(path);
    

       var exception = await Record.ExceptionAsync(() => _service.UploadAsync(path, pdfStream, new Filemetadata
       {
           FileName = "report.pdf",
           FileType = "application/pdf",
           FileSize = 582394,
           DateCreated = DateTime.Now
       }) );
        Assert.Null(exception);


        // download 

        var download = await _service.DownloadAsync(path);
        Assert.NotNull(download);
        Assert.Equal(pdfStream , download);
    }
    [Fact]
    public async Task DownloadAsync_EmptyPath_ShoulThrowArgumentException()
    {

        await Assert.ThrowsAsync<ArgumentException>(() => _service.DownloadAsync(""));

    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnEmpty()
    {
         string path = "documents/report.pdf";
        using Stream pdfStream = File.OpenRead(path);
    

       var exception = await Record.ExceptionAsync(() => _service.UploadAsync(path, pdfStream, new Filemetadata
       {
           FileName = "report.pdf",
           FileType = "application/pdf",
           FileSize = 582394,
           DateCreated = DateTime.Now
       }) );
        var deleteErr = await Record.ExceptionAsync(() => _service.DeleteAsync(path));
        Assert.Null(deleteErr);
    }
    [Fact]
    public async Task DeleteAsync_DeletingNonExistentObject_ShouldNotProduceAnError()
    {
       var exception = await Record.ExceptionAsync(() => _service.DeleteAsync(""));
       Assert.Null(exception);
    }
    

    [Fact]
    public async Task ExistsAsync_ExistingObject_ShoulsReturnTrue()
    {
        string path = "documents/report.pdf";
        using Stream pdfStream = File.OpenRead(path);
    

       var exception = await Record.ExceptionAsync(() => _service.UploadAsync(path, pdfStream, new Filemetadata
       {
           FileName = "report.pdf",
           FileType = "application/pdf",
           FileSize = 582394,
           DateCreated = DateTime.Now
       }) );
        Assert.Null(exception);

        // check it exists
        Assert.True(_service.ExistsAsync(path));
    }
    [Fact]
    public async Task ExistsAsync_NonExistingObject_ShoulsReturnFalse()
    {
        Assert.False(_service.ExistsAsync("images/logo.png"));
    }

    [Fact]
    public async Task GetMetadataAsync_ValidInputs_ShouldReturnMetadata()
    {
        string path = "documents/report.pdf";
        using Stream pdfStream = File.OpenRead(path);
    

       var exception = await Record.ExceptionAsync(() => _service.UploadAsync(path, pdfStream, new Filemetadata
       {
           FileName = "report.pdf",
           FileType = "application/pdf",
           FileSize = 582394,
           DateCreated = DateTime.Now
       }) );
       Assert.Null(exception);

        // check it exists
        Assert.True(_service.ExistsAsync(path));

        var ExpectedOutput = new Filemetadata()
        {
           FileName = "report.pdf",
           FileType = "application/pdf",
           FileSize = 582394,
           DateCreated = DateTime.Now
        };

        Filemetadata metadata = await _service.GetMetadataAsync("report.pdf");
        Assert.Equal(ExpectedOutput, metadata);
    }
    [Fact]
    public async Task UpdateMetadataAsync_ValidInputs_ShouldUpdateMetadata()
    {
        string path = "documents/report.pdf";
        using Stream pdfStream = File.OpenRead(path);

       var exception = await Record.ExceptionAsync(() => _service.UploadAsync(path, pdfStream, new Filemetadata
       {
           FileName = "report.pdf",
           FileType = "application/pdf",
           FileSize = 582394,
           DateCreated = DateTime.Now
       }) );
       Assert.Null(exception);

        // check it exists
        Assert.True(_service.ExistsAsync(path));
        //var Updated = _service.GetMetadataAsync("documents/report.pdf");

        var UpdatedOutput = new Filemetadata()
        {
           FileName = "report.pdf",
           FileType = "application/word",
           FileSize = 582394,
           DateCreated = DateTime.Now
        };

        var result = _service.UpdateMetadataAsync("documents/report.pdf", UpdatedOutput, CancellationToken.None);
        Filemetadata metadata = await _service.GetMetadataAsync("report.pdf");
        Assert.Equal(metadata, UpdatedOutput);
    }

       [Fact]
    public async Task UploadAsync_Negative_file_size_throws()
    {
        string path = "documents/report.pdf";
        using Stream pdfStream = File.OpenRead(path);
       await Assert.ThrowsAsync<ArgumentException>(() => _service.UploadAsync(path, pdfStream, new Filemetadata
       {
           FileName = "report.pdf",
           FileType = "application/pdf",
           FileSize = -582394,
           DateCreated = DateTime.Now
       }) );
    }
       [Fact]
    public async Task UploadAsync_Empty_file_Name_throws()
    {
        string path = "documents/report.pdf";
        using Stream pdfStream = File.OpenRead(path);
       await Assert.ThrowsAsync<ArgumentException>(() => _service.UploadAsync(path, pdfStream, new Filemetadata
       {
           FileName = "",
           FileType = "application/pdf",
           FileSize = -582394,
           DateCreated = DateTime.Now
       }) );
    }
       [Fact]
    public async Task UploadAsync_Empty_file_Type_throws()
    {
        string path = "documents/report.pdf";
        using Stream pdfStream = File.OpenRead(path);
       await Assert.ThrowsAsync<ArgumentException>(() => _service.UploadAsync(path, pdfStream, new Filemetadata
       {
           FileName = "report.pdf",
           FileType = "application/pdf",
           FileSize = -582394,
           DateCreated = DateTime.Now
       }) );
    }
       [Fact]
    public async Task Cancellation_Token_Works()
    {
        string path = "documents/report.pdf";
        using Stream pdfStream = File.OpenRead(path);
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        CancellationToken token = cts.Token;
        await Assert.ThrowsAsync<OperationCanceledException>(() => _service.UploadAsync(
            path,
            pdfStream,
            new Filemetadata
            {
           FileName = "report.pdf",
           FileType = "application/pdf",
           FileSize = 582394,
           DateCreated = DateTime.Now
            }, token));
    }



}




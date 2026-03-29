using System;
using System.ComponentModel.DataAnnotations;

namespace DocumentManagerApp.Models;

public class Document
{
    public int Id { get; set; }

    public required string FileName { get; set; }

    public required string OriginalName { get; set; }

    public required string UserId { get; set; }

    public DateTime UploadDate { get; set; } = DateTime.UtcNow;
}

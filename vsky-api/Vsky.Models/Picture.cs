using System;
using Vsky.Core;

namespace Vsky.Models;

public class Picture : BaseEntity
{
    public string MimeType { get; set; }

    public string SeoFilename { get; set; }

    public string AltAttribute { get; set; }

    public string TitleAttribute { get; set; }
    public string VirtualPath { get; set; }
    public DateTime? CreatedOnUtc { get; set; }
    public string CreatedById { get; set; }    
    public bool Deleted { get; set; }
}
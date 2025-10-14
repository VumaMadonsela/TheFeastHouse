using System.Web;

namespace _2025Grp005.Models
{
    public class VideoUploadViewModel
    {
        public int ApplicationId { get; set; }
        public HttpPostedFileBase VideoFile { get; set; }
    }
}

using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceBL.Services.Interface
{
    public interface IAttachmentService
    {
        public string? Upload(string folderName, IFormFile file);
        bool Delete(string fileName, string folderName);
    }
}

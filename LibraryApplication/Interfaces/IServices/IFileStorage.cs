using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryApplication.Interfaces.IServices
{
    public interface IFileStorage
    {
        Task<string> SaveAsync(Stream content, string extension, CancellationToken ct = default);
        void Delete(string Url); 
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StamfordLearnHub.Services
{
    public interface IMailService
    {
        Task SendEmailAsync(string toEmail, string subject, string content);

    }
}

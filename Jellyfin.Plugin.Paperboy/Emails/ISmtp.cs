using System.Threading.Tasks;

namespace Jellyfin.Plugin.Paperboy.Emails
{
    public interface ISmtp
    {
        Task SendMail(string htmlBody);
    }
}

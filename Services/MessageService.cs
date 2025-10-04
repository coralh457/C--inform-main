using System.Collections.Generic;
using System.Linq;
using UniversityWinForms.Models;

namespace UniversityWinForms.Services
{
    public static class MessageService
    {
        public static IEnumerable<MessageItem> SortByDate(IEnumerable<MessageItem> msgs, bool descending = true)
            => descending ? msgs.OrderByDescending(m => m.SentAt) : msgs.OrderBy(m => m.SentAt);

        public static IEnumerable<MessageItem> SortByFavorite(IEnumerable<MessageItem> msgs)
            => msgs.OrderByDescending(m => m.Favorite).ThenByDescending(m => m.SentAt);

        public static IEnumerable<MessageItem> SortByImportance(IEnumerable<MessageItem> msgs)
            => msgs.OrderByDescending(m => m.Importance).ThenByDescending(m => m.SentAt);
    }
}

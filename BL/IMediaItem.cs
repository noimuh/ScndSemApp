using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineMate.BL
{
    public interface IMediaItem
    {
        string Title { get; set; }
        string GetDescription();
    }
}

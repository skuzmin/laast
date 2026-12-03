using System.Threading.Tasks;
using Avalonia;

namespace Laast.Client.Services;

public interface ICoordinatesPickerService
{
    public Task<PixelPoint?> PickCoordinates();
}
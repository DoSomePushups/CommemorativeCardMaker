namespace UI;

public interface IImagePicker
{
    public Task<string?> PickAsync();
}
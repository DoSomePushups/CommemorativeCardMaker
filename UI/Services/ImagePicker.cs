namespace UI;

public sealed class ImagePicker : IImagePicker
{
    public async Task<string?> PickAsync()
    {
        var result = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = "Выбери изображение",
            FileTypes = FilePickerFileType.Images
        });

        if (result is null)
            return null;

        await using var source = await result.OpenReadAsync();
        return await PhotoFile.SaveAsync(source, result.FileName);
    }
}
using gymus_server.Shared.Utlis;

namespace gymus_server.Shared.FileStorage;

public static class FileStorageEndpoints
{
    extension(IEndpointRouteBuilder app)
    {
        public void MapFileStorageEndpoints()
        {
            app.MapGet(
                    "/",
                    () =>
                    {
                        var result = Helpers.DeleteAllFiles();
                        return result
                            ? Results.Ok("Successfully deleted all files")
                            : Results.Problem("Failed to delete all files!");
                    }
                )
                .RequireAuthorization();

            app.MapDelete(
                    "api/files/{filename}",
                    (string filename) =>
                    {
                        Helpers.DeleteFile(filename);
                        return Results.Ok("Successfully deleted file!");
                    }
                )
                .RequireAuthorization();

            app.MapGet(
                    "api/files/download/{filename}",
                    (string filename) =>
                    {
                        var filePath = Path.Combine(
                            Directory.GetCurrentDirectory(),
                            "wwwroot",
                            "Uploads",
                            filename
                        );

                        var extension = Path.GetExtension(filename).Substring(".".Length);

                        return Results.File(
                            filePath,
                            $"image/{extension}",
                            filename
                        );
                    }
                )
                .RequireAuthorization();

            app.MapPost(
                    "api/files/upload",
                    async (IFormFile file) =>
                    {
                        var fileName = await Helpers.UploadFile(file);
                        return Results.Ok(new { fileName });
                    }
                )
                .RequireAuthorization();
        }
    }
}
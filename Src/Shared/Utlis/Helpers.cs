using System.Security.Claims;
using Dapper;
using gymus_server.GymusApp.Memberships.Dtos.Requests;
using gymus_server.GymusApp.Memberships.Models;
using gymus_server.Shared.Dtos;
using gymus_server.Shared.Enums;
using Npgsql;

namespace gymus_server.Shared.Utlis;

public static class Helpers
{
    /**
     * <summary>Get the active authenticated user from claims principle</summary>
     * <param name="context">The HttpContext of the actual Request</param>
     * <returns>return the user id, 0 of the id is null</returns>
     */
    public static int GetActiveUserId(HttpContext context)
    {
        return Convert.ToInt32(
            context.User.FindFirstValue(nameof(Claims.UserId)) ?? "0"
        );
    }

    /**
     * <summary>Check if the comes from client side is valid</summary>
     * <param name="id">Id comes from url path parameter</param>
     * <returns>returns true if the id is valid, otherwise return false</returns>
     */
    public static bool IsIdValid(int id)
    {
        return int.IsNegative(id) || id == 0;
    }

    /**
     * <summary>upload file comes from multipart form-data request to wwwroot folder.</summary>
     * <summary>the function return the relative path of the file, which will be stored in database later.</summary>
     * <summary>this path will be sent to client and used in each request.</summary>
     * <param name="file">the file uploaded</param>
     * <returns>returns the relative path of the file</returns>
     */
    public static async Task<string?> UploadFile(IFormFile? file)
    {
        if (file == null) return null;
        /***
         * validate the length of the file
         * if 0 throw exception that is empty
         */
        if (file.Length == 0) throw new Exception("File is empty");

        /***
         * validate the size of the file
         * if exceed throw exception that that is exceeded
         */

        if (file.Length > 1024 * 512) throw new Exception("File is more than 5 mb");

        /***
         *
         */
        var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads");

        if (!Directory.Exists(uploadFolder)) Directory.CreateDirectory(uploadFolder);

        /***
         * validate the extensions allowed
         */
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf" };
        var fileExtension = Path.GetExtension(file.FileName).ToLower();

        if (!allowedExtensions.Contains(fileExtension))
            throw new Exception("invalid file extension, try [.jpg, .jpeg, .png,.pdf]");

        var fileName = $"{Guid.NewGuid()}{fileExtension}";
        var filePath = Path.Combine(uploadFolder, fileName);

        var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);
        await stream.DisposeAsync();
        stream.Close();

        return fileName;
    }

    /**
     * <summary>
     *     an overload for upload function to check whether the file exists
     *     while updating member documents
     * </summary>
     */
    public static async Task<string?> UploadFile(IFormFile? file, string oldName)
    {
        if (file == null) return null;
        /***
         * validate the length of the file
         * if 0 throw exception that is empty
         */
        if (file.Length == 0) throw new Exception("File is empty");

        /***
         * validate the size of the file
         * if exceed throw exception that that is exceeded
         */

        if (file.Length > 1024 * 512) throw new Exception("File is more than 5 mb");

        /***
         *
         */
        var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads");

        /*
         * create the directory if not existed
         */
        if (!Directory.Exists(uploadFolder)) Directory.CreateDirectory(uploadFolder);

        /*
         * delete the file if already exists
         */
        if (File.Exists(Path.Combine(uploadFolder, oldName)))
            File.Delete(Path.Combine(uploadFolder, oldName));
        /***
         * validate the extensions allowed
         */
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf" };
        var fileExtension = Path.GetExtension(file.FileName).ToLower();

        if (!allowedExtensions.Contains(fileExtension))
            throw new Exception("invalid file extension, try [.jpg, .jpeg, .png,.pdf]");

        var fileName = $"{Guid.NewGuid()}{fileExtension}";
        var filePath = Path.Combine(uploadFolder, fileName);

        var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);
        await stream.DisposeAsync();
        stream.Close();

        return fileName;
    }

    /// <summary>
    ///     delete file from the uploads folder in wwwroot directory
    /// </summary>
    /// <param name="fileName">the relative file path</param>
    /// <remarks>don't add wwwroot to the file path, it will be added automatically in the function</remarks>
    public static void DeleteFile(string? fileName)
    {
        if (fileName == null) return;

        var path = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot",
            "Uploads",
            fileName
        );
        if (File.Exists(path)) File.Delete(path);
    }

    public static bool DeleteAllFiles()
    {
        var path = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot",
            "Uploads"
        );

        if (Directory.Exists(path))
        {
            Directory.Delete(path, true);
            foreach (var file in Directory.EnumerateFiles(path)) File.Delete(file);
            return true;
        }

        return false;
    }

    /**
     * <summary>
     *     Map the response comes from data based to paged response dto, this function is generic &
     *     static
     * </summary>
     * <param name="pageNumber">page number from the url query parameter, default is 1</param>
     * <param name="pageSize">send the page size param comes from url query parameter, default is 9</param>
     * <param name="totalItems">total items after pagination</param>
     * <param name="value">data comes from database</param>
     * <returns>return paged response object</returns>
     */
    public static PagedResponse<T> ToPagedResponse<T>(
        int pageNumber,
        int pageSize,
        long totalItems,
        T value
    )
    {
        var content = value;
        var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
        var hasNextPage = pageNumber < totalPages;
        var hasPreviousPage = pageNumber > 1;

        return new PagedResponse<T>(
            content,
            pageSize,
            totalItems,
            totalPages,
            hasNextPage,
            hasPreviousPage
        );
    }

    public static async Task<Dictionary<FilesNames, string?>> UploadFiles(
        RegisterMemberRequestDto dto
    )
    {
        var birthCertificate = await UploadFile(dto.BirthCertificate);
        var medicalCertificate = await UploadFile(dto.MedicalCertificate);
        var personalPhoto = await UploadFile(dto.PersonalPhoto);
        var parentalAuthorization = await UploadFile(dto.ParentalAuthorization);

        return new Dictionary<FilesNames, string?>
        {
            {
                FilesNames.BirthCertificate,
                birthCertificate ?? throw new Exception("birthCertificate should not be null")
            },
            {
                FilesNames.MedicalCertificate,
                medicalCertificate ?? throw new Exception("medicalCertificate should not be null")
            },
            {
                FilesNames.PersonalPhoto,
                personalPhoto ?? throw new Exception("personalPhoto should not null")
            },
            { FilesNames.ParentalAuthorization, parentalAuthorization }
        };
    }

    public static async Task<T?> ExecuteReport<T>(
        string query,
        int userId,
        NpgsqlConnection connection
    )
    {
        try
        {
            return await connection.ExecuteScalarAsync<T>(query, new { userId });
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public static void DeleteMemberDocumentFiles(MemberDocumentEntity documents)
    {
        HashSet<string?> files =
        [
            documents.MedicalCertificate,
            documents.BirthCertificate,
            documents.PersonalPhoto,
            documents.ParentalAuthorization
        ];
        foreach (var file in files) DeleteFile(file);
    }
}
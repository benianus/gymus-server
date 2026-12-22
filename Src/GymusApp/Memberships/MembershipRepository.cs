using Dapper;
using gymus_server.GymusApp.Memberships.Models;
using gymus_server.Src.GymusApp.Memberships.Dtos.Responses;
using gymus_server.Src.Shared.Database.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using static gymus_server.Shared.Utlis.Helpers;

namespace gymus_server.GymusApp.Memberships.Repositories;

public class MembershipRepository(NpgsqlDataSource pgDb, GymusDbContext db)
{
    public async Task<bool> IsUserOwnMembership(int memberId, int userId)
    {
        const string query = """
                             select count(id) > 0 as is_owner
                             from members
                             where id = @memberId and created_by = @userId;
                             """;

        await using var connection = await pgDb.OpenConnectionAsync();

        try
        {
            return await connection.ExecuteScalarAsync<bool>(
                query,
                new { memberId, userId }
            );
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<List<MemberEntity>> GetAllMembers(
        int limit,
        int offset,
        int userId
    )
    {
        const string query = """
                                select
                                     m.id,
                                     m.first_name,
                                     m.last_name,
                                     m.email,
                                     m.phone_number,
                                     m.address,
                                     m.birthdate,
                                     ms.end_date,
                                     md.personal_photo,
                                     m.created_by,
                                     m.created_at,
                                     m.updated_at,
                                     count(m.id) over() as total_items
                             from members m
                                         join member_documents md on m.id = md.member_id
                                         join memberships ms on m.id = ms.member_id
                                         join users u on m.created_by = u.id
                             where u.id = @userId
                             order by m.created_at desc
                             limit @limit offset @offset;
                             """;

        DefaultTypeMap.MatchNamesWithUnderscores = true;
        await using var connection = await pgDb.OpenConnectionAsync();

        try
        {
            return
            [
                .. await connection.QueryAsync<MemberEntity>(
                    query,
                    new
                    {
                        limit,
                        offset,
                        userId
                    }
                )
            ];
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<MemberCardResponseDto?> GetMemberCard(
        int memberId,
        int userId
    )
    {
        const string query = """
                             select  mc.id as member_card_id,
                                     m.id as member_id,
                                     m.first_name,
                                     m.last_name,
                                     m.birthdate,
                                     mc.join_date,
                                     ms.start_date,
                                     ms.end_date,
                                     md.personal_photo,
                                     (select ma.checked_date
                                     from  member_attendances ma
                                     where ma.member_id = @memberId
                                     order by ma.checked_date desc
                                     limit 1) as check_date,
                                     (select mr.renewed_date
                                     from membership_renewals mr
                                     where mr.member_id = @memberId
                                     order by mr.renewed_date desc
                                     limit 1) as last_renewal
                             from members m
                             join members_cards mc on mc.member_id = m.id
                             join memberships ms on ms.member_id = m.id
                             join member_documents md on md.member_id = m.id
                             join users u on u.id = m.created_by
                             where m.id = @memberId and u.id = @userId;
                             """;
        await using var connection = await pgDb.OpenConnectionAsync();
        DefaultTypeMap.MatchNamesWithUnderscores = true;
        try
        {
            return await connection
                .QuerySingleOrDefaultAsync<MemberCardResponseDto>(
                    query,
                    new { memberId, userId }
                );
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<HashSet<RecentMemberChecksInDto>> GetRecentMemberChecks(
        int userId
    )
    {
        const string query = """
                             select m.id,
                                     m.first_name,
                                     m.last_name,
                                     md.personal_photo,
                                     (select mt.name
                                     from membership_types mt
                                     where mt.id = ms.membership_type_id) as membership_type,
                                     ms.end_date > current_date as status,
                                     ma.created_at as checked_in_at
                             from members m
                                         join memberships ms ON m.id = ms.member_id
                                         join member_documents md on m.id = md.member_id
                                         join member_attendances ma on m.id = ma.member_id
                                         join users u on m.created_by = u.id
                             where u.id = @userId
                             order by ma.created_at desc
                             limit 2;
                             """;
        await using var connection = await pgDb.OpenConnectionAsync();
        DefaultTypeMap.MatchNamesWithUnderscores = true;
        try
        {
            return
            [
                .. await connection.QueryAsync<RecentMemberChecksInDto>(
                    query,
                    new { userId }
                )
            ];
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<int> RegisterMember(RegisterMemberEntity entity, int userId)
    {
        const string createMember = """
                                    insert into members (first_name, last_name, birthdate, email,
                                                         phone_number, address, created_by, created_at,
                                                         updated_at)
                                    values (@firstName, @lastName, @birthdate, @email, @phoneNumber,
                                            @address, @createdBy, @createdAt, @updatedAt)
                                    returning id;
                                    """;

        const string saveMemberDocument = """
                                          insert into member_documents (birth_certificate,
                                                                        medical_certificate,
                                                                        personal_photo,
                                                                        parental_authorization,
                                                                        member_id, added_by,
                                                                        created_at, updated_at)
                                          values (@birthCertificate, @medicalCertificate,
                                                  @personalPhoto, @parentalAuthorization,
                                                  @memberId, @addedBy, @createdAt, @updatedAt);
                                          """;

        const string getMembershipTypeByName = """
                                               select id
                                               from membership_types
                                               where name = @name;
                                               """;

        const string createMembership = """
                                        insert into memberships (member_id, start_date, end_date,
                                                                 membership_type_id, created_by,
                                                                 created_at, updated_at)
                                        values (@memberId, @startDate, @endDate, @membershipTypeId,
                                                @createdBy, @createdAt, @updated_At)
                                        returning id;
                                        """;

        const string createMemberCard = """
                                        insert into members_cards (join_date, member_id,
                                                                   membership_id, created_by,
                                                                   created_at,updated_at)
                                        values (@joinDate, @memberId, @membershipId, @createdBy,
                                                @createdAt, @updated_At);
                                        """;

        DefaultTypeMap.MatchNamesWithUnderscores = true;
        await using var connection = await pgDb.OpenConnectionAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            /*
             * create a new member
             */
            var createMemberParams = new
            {
                firstName = entity.FirstName,
                lastName = entity.LastName,
                email = entity.Email,
                phoneNumber = entity.PhoneNumber,
                address = entity.Address,
                birthdate = entity.Birthdate,
                createdBy = userId,
                createdAt = DateTime.Now,
                updatedAt = DateTime.Now
            };

            var memberId = await connection.ExecuteScalarAsync<int>(
                createMember,
                createMemberParams,
                transaction
            );

            /***
             * save member documents
             */
            var saveMemberDocumentParams = new
            {
                birthCertificate = entity.BirthCertificate,
                medicalCertificate = entity.MedicalCertificate,
                personalPhoto = entity.PersonalPhoto,
                parentalAuthorization = entity.ParentalAuthorization,
                memberId,
                addedBy = userId,
                createdAt = DateTime.Now,
                updatedAt = DateTime.Now
            };

            await connection.ExecuteAsync(
                saveMemberDocument,
                saveMemberDocumentParams,
                transaction
            );

            /***
             * get membership type id by name
             */
            var membershipTypeId = await connection.ExecuteScalarAsync<int>(
                getMembershipTypeByName,
                new { name = entity.MembershipType },
                transaction
            );

            /***
             * create membership
             */
            var createMembershipParams = new
            {
                memberId,
                startDate = DateTime.Now,
                endDate = DateTime.Now.AddDays(30),
                membershipTypeId,
                createdBy = userId,
                createdAt = DateTime.Now,
                updated_At = DateTime.Now
            };
            var membershipId = await connection.ExecuteScalarAsync<int>(
                createMembership,
                createMembershipParams,
                transaction
            );

            /***
             * create member card
             */
            var createMemberCardParas = new
            {
                joinDate = DateTime.Now,
                memberId,
                membershipId,
                createdBy = userId,
                createdAt = DateTime.Now,
                updated_At = DateTime.Now
            };
            await connection.ExecuteAsync(
                createMemberCard,
                createMemberCardParas,
                transaction
            );

            await transaction.CommitAsync();

            return 1;
        }
        catch (Exception e)
        {
            await transaction.RollbackAsync();

            /***
             * delete files from disk if transaction failed
             */
            DeleteMemberDocumentFiles(
                new MemberDocumentEntity
                {
                    MedicalCertificate = entity.MedicalCertificate,
                    BirthCertificate = entity.BirthCertificate,
                    PersonalPhoto = entity.PersonalPhoto,
                    ParentalAuthorization = entity.ParentalAuthorization
                }
            );

            throw;
        }
    }

    public async Task<int> RecordAttendance(int memberId, int userId)
    {
        const string checkInMemberQuery = """
                                             insert into member_attendances (checked_date, member_id, created_by, created_at, updated_at)
                                             values (@checkedDate, @memberId, @createdBy,  @createdAt, @updatedAt)
                                             returning id;
                                          """;
        await using var connection = await pgDb.OpenConnectionAsync();
        try
        {
            return await connection.ExecuteScalarAsync<int>(
                checkInMemberQuery,
                new
                {
                    checkedDate = DateOnly.FromDateTime(DateTime.Now),
                    memberId,
                    createdBy = userId,
                    createdAt = DateTime.Now,
                    updatedAt = DateTime.Now
                }
            );
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<int> RenewMembership(int memberId, int userId)
    {
        const string renewMembershipQuery = """
                                            update memberships 
                                            set start_date = @startDate,
                                                end_date = @endDate
                                            where member_id = @memberId and created_by = @userId
                                            returning id;
                                            """;
        const string saveRenewalQuery = """
                                        insert into membership_renewals (member_id, renewed_date,
                                                                         membership_id, created_by,
                                                                         created_at, updated_at)
                                        values (@memberId, @renewalDate, @membershipId, @createdBy,
                                                @createdAt, @updatedAt)
                                        returning id;
                                        """;

        await using var connection = await pgDb.OpenConnectionAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            var membershipId = await connection.ExecuteScalarAsync<int>(
                renewMembershipQuery,
                new
                {
                    startDate = DateTime.Now,
                    endDate = DateTime.Now.AddDays(30),
                    memberId,
                    userId
                },
                transaction
            );

            await connection.ExecuteScalarAsync<int>(
                saveRenewalQuery,
                new
                {
                    memberId,
                    renewalDate = DateTime.Now,
                    membershipId,
                    createdBy = userId,
                    createdAt = DateTime.Now,
                    updatedAt = DateTime.Now
                },
                transaction
            );

            await transaction.CommitAsync();

            return 1;
        }
        catch (Exception e)
        {
            await transaction.RollbackAsync();
            Console.WriteLine(e);
            throw;
        }
    }


    public async Task<int> DeleteMember(int memberId, int userId)
    {
        const string query =
            """
            delete from members 
            where id = @memberId and created_by = @userId;
            """;

        await using var connection = await pgDb.OpenConnectionAsync();
        try
        {
            return await connection.ExecuteAsync(
                query,
                new
                    { memberId, userId }
            );
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<int> UpdateMember(
        int memberId,
        int userId,
        UpdateMemberEntity entity
    )
    {
        const string updateMemberQuery = """
                                         update members
                                         set email = @email,
                                             phone_number = @phoneNumber,
                                             address = @address,
                                             updated_at = @updatedAt
                                         where id = @memberId and created_by = @createdBy;
                                         """;

        const string updateMemberDocumentsQuery = """
                                                    update member_documents
                                                    set medical_certificate = @medicalCertificate,
                                                        birth_certificate = @birthCertificate,
                                                        personal_photo = @personalPhoto,
                                                        parental_authorization = @parentalAuthorization,
                                                        updated_at = @updatedAt
                                                    where id = @memberId and added_by = @addedBy;
                                                  """;

        const string updateMembershipTypeQuery = """
                                                     update memberships
                                                     set membership_type_id = (select id
                                                                               from membership_types
                                                                               where name = @membershipTypeName),
                                                         updated_at = @updatedAt
                                                       where member_id = @memberId
                                                       and  created_by = @createdBy;
                                                 """;

        await using var connection = await pgDb.OpenConnectionAsync();
        await using var transaction = await connection.BeginTransactionAsync();
        try
        {
            await connection.ExecuteAsync(
                updateMemberQuery,
                new
                {
                    email = entity.Email,
                    phoneNumber = entity.PhoneNumber,
                    address = entity.Address,
                    memberId,
                    createdBy = userId,
                    updatedAt = DateTime.Now
                },
                transaction
            );

            await connection.ExecuteAsync(
                updateMemberDocumentsQuery,
                new
                {
                    medicalCertificate = entity.MedicalCertificate,
                    birthCertificate = entity.BirthCertificate,
                    personalPhoto = entity.PersonalPhoto,
                    parentalAuthorization = entity.ParentalAuthorization,
                    memberId,
                    addedBy = userId,
                    updatedAt = DateTime.Now
                },
                transaction
            );

            await connection.ExecuteAsync(
                updateMembershipTypeQuery,
                new
                {
                    membershipTypeName = entity.MembershipType,
                    updatedAt = DateTime.Now,
                    memberId,
                    createdBy = userId
                },
                transaction
            );

            await transaction.CommitAsync();

            return 1;
        }
        catch (Exception e)
        {
            await transaction.RollbackAsync();
            Console.WriteLine(e);
            DeleteMemberDocumentFiles(
                new MemberDocumentEntity
                {
                    MedicalCertificate = entity.MedicalCertificate,
                    BirthCertificate = entity.BirthCertificate,
                    PersonalPhoto = entity.PersonalPhoto,
                    ParentalAuthorization = entity.ParentalAuthorization
                }
            );
            throw;
        }
    }

    public async Task<MemberDocumentEntity?> GetMemberDocuments(
        int memberId,
        int userId
    )
    {
        const string query = """
                             select medical_certificate, birth_certificate, personal_photo, parental_authorization
                             from member_documents
                             where member_id = @memberId and added_by = @addedBy;
                             """;
        DefaultTypeMap.MatchNamesWithUnderscores = true;
        await using var connection = await pgDb.OpenConnectionAsync();
        try
        {
            var querySingleOrDefaultAsync =
                await connection.QuerySingleOrDefaultAsync<MemberDocumentEntity>(
                    query,
                    new { memberId, addedBy = userId }
                );
            return querySingleOrDefaultAsync;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<DateOnly?> GetMembershipEndDate(int memberId, int userId)
    {
        try
        {
            return await db.Memberships
                .Where(m => m.MemberId == memberId && m.CreatedBy == userId)
                .Select(m => m.EndDate)
                .FirstOrDefaultAsync();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<DateOnly?> GetMemberCheckDate(int memberId, int userId)
    {
        try
        {
            return await db.MemberAttendances
                .Where(m => m.MemberId == memberId && m.CreatedBy == userId)
                .OrderByDescending(m => m.CheckedDate)
                .Select(m => m.CheckedDate)
                .FirstOrDefaultAsync();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}
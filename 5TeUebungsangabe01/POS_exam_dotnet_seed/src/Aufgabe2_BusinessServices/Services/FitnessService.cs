using Aufgabe1_ORMapping.Infrastructure;
using Aufgabe1_ORMapping.Model;
using Aufgabe2_BusinessServices.DTOs;
using Aufgabe2_BusinessServices.Mapper;
using Microsoft.EntityFrameworkCore;

namespace Aufgabe2_BusinessServices.Services;

public class FitnessService : IFitnessService
{
    private readonly FitnessContext _db;
    
    public FitnessService(FitnessContext db)
    {
        _db = db;
    }

    ///Diese Methode soll alle Teilnahmen (Participations) eines Mitglieds zurückliefern. Vergleichen
    /// Sie dafür die Member ID mit dem übergebenen Parameter memberId.
    public async Task<IReadOnlyList<ParticipationDto>> GetParticipationsOfMember(
        int memberId)
    {
        var participations = await _db.Participations
            .Include(p => p.Member)
            .Include(p => p.TrainingSession)
            .Where(p => p.Member.Id == memberId)
            .ToListAsync();

        return participations
            .Select(FitnessMapper.ToDto)
            .ToList();
    }
    
    ///Diese Methode soll alle Training Sessions zurückliefern, die voll sind.
    /// Eine Training Ses sion ist voll, wenn die Anzahl
    /// der Teilnehmer(Participations) gleich der Anzahl in MaxPartici pants ist.
    public Task<IReadOnlyList<TrainingSessionDto>> GetFullTrainingSessions()
    {
        throw new NotImplementedException();
    }

    ///Diese Methode soll alle Training Sessionszurückliefern,
    /// in denen (mindestens) ein Mitglied den übergebenen membershipType besitzt.
    public Task<IReadOnlyList<TrainingSessionDto>> GetSessionsWithMembershipType(string membershipType)
    {
        throw new NotImplementedException();
    }

    public Task<ParticipationDto> GetFirstParticipationOfMember(int memberId)
    {
        throw new NotImplementedException();
    }
}
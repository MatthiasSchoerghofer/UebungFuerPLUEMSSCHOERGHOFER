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
    public async Task<IReadOnlyList<TrainingSessionDto>> GetFullTrainingSessions()
    {
        var tsesh = await _db.TrainingSessions
            .Where(t => t.MaxParticipants == t.Participations.Count)
            .ToListAsync();

        return tsesh.Select(FitnessMapper.ToDto).ToList();
    }

    ///Diese Methode soll alle Training Sessionszurückliefern,
    /// in denen (mindestens) ein Mitglied den übergebenen membershipType besitzt.
    public async Task<IReadOnlyList<TrainingSessionDto>> GetSessionsWithMembershipType(string membershipType)
    {
        var sessions = await _db.TrainingSessions
            .Where(t => t.Participations.Any(p => p.Member.MembershipType == membershipType))
            .Include(t => t.Participations)
            .Include(t => t.Trainer)
            .ToListAsync();

        return sessions.Select(FitnessMapper.ToDto).ToList();
    }

    
    public async Task<ParticipationDto> GetFirstParticipationOfMember(int memberId)
    {
        var participation = await _db.Participations
            .Include(p => p.Member)
            .Include(p => p.TrainingSession)
            .Where(p => p.Member.Id == memberId)
            .OrderBy(p => p.TrainingSession.Time)
            .ThenBy(p => p.Id)
            .FirstOrDefaultAsync();

        if (participation is null)
        {
            throw new InvalidOperationException(
                $"Keine Teilnahme für Mitglied {memberId} gefunden.");
        }

        return FitnessMapper.ToDto(participation);
    }
}
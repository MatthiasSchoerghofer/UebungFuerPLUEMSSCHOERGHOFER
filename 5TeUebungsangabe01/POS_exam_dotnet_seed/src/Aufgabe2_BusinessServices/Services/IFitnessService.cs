using Aufgabe2_BusinessServices.DTOs;

namespace Aufgabe2_BusinessServices.Services;

public interface IFitnessService
{
    Task<IReadOnlyList<ParticipationDto>> GetParticipationsOfMember(int memberId);

    Task<IReadOnlyList<TrainingSessionDto>> GetFullTrainingSessions();

    Task<IReadOnlyList<TrainingSessionDto>> GetSessionsWithMembershipType(string membershipType);
    
    Task<ParticipationDto> GetFirstParticipationOfMember(int memberId);
}
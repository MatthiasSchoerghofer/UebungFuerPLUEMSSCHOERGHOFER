using Aufgabe1_ORMapping.Model;
using Aufgabe2_BusinessServices.DTOs;

namespace Aufgabe2_BusinessServices.Mapper;

public static class FitnessMapper
{
    public static ParticipationDto ToDto(Participation participation) => new(
        participation.Id,
        participation.TrainingSession.Id,
        participation.Member.Id,
        participation.Rating);

    public static TrainingSessionDto ToDto(TrainingSession trainingSession) => new(
        trainingSession.Id,
        trainingSession.Type,
        trainingSession.Time,
        trainingSession.Participations.Count,
        trainingSession.Trainer.Id);
}
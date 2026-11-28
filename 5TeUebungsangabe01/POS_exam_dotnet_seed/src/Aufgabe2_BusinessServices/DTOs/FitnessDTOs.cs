namespace Aufgabe2_BusinessServices.DTOs;

public record ParticipationDto(
    int Id,
    int TrainingSessionId,
    int MemberId,
    int? Rating);

public record TrainingSessionDto(
    int Id,
    string Type,
    DateTime Time,
    int ParticipantCount,
    int TrainerId);
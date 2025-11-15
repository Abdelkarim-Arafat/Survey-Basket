namespace SurveyBasket.Services.Interfaces;

public interface INotificationService
{
    Task SendNewPollsNotification(int? pollId = null);
}
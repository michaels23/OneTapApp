using CommunityToolkit.Mvvm.Input;
using One_Tap_App.Models;

namespace One_Tap_App.PageModels;

public interface IProjectTaskPageModel
{
	IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
	bool IsBusy { get; }
}
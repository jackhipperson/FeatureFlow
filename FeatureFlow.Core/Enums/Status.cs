namespace FeatureFlow.Core.Enums;

using System.ComponentModel.DataAnnotations;

public enum Status
{
    Open = 0,
    [Display(Name = "In Progress")]
    InProgress = 1,
    Done = 2
}

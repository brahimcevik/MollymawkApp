using System;

namespace MollymawkApp.Core.Interfaces
{
    public enum AssessmentModule
    {
        None,
        Arithmetic,
        NumberSequence,
        AuditoryMemory,
        Completed
    }

    public interface ITestFlowService
    {
        AssessmentModule CurrentModule { get; }
        event EventHandler<AssessmentModule> ModuleChanged;
        
        void StartAssessment();
        void CompleteCurrentModule();
        void Reset();
    }
}

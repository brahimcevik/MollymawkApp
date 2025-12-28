using System;
using MollymawkApp.Core.Interfaces;

namespace MollymawkApp.Core.Services
{
    public class TestFlowService : ITestFlowService
    {
        public AssessmentModule CurrentModule { get; private set; } = AssessmentModule.None;

        public event EventHandler<AssessmentModule> ModuleChanged;

        public void StartAssessment()
        {
            CurrentModule = AssessmentModule.Arithmetic;
            OnModuleChanged();
        }

        public void CompleteCurrentModule()
        {
            switch (CurrentModule)
            {
                case AssessmentModule.Arithmetic:
                    CurrentModule = AssessmentModule.NumberSequence;
                    break;
                case AssessmentModule.NumberSequence:
                    CurrentModule = AssessmentModule.AuditoryMemory;
                    break;
                case AssessmentModule.AuditoryMemory:
                    CurrentModule = AssessmentModule.Completed;
                    break;
                default:
                    CurrentModule = AssessmentModule.None;
                    break;
            }
            OnModuleChanged();
        }

        public void Reset()
        {
            CurrentModule = AssessmentModule.None;
            OnModuleChanged();
        }

        private void OnModuleChanged()
        {
            ModuleChanged?.Invoke(this, CurrentModule);
        }
    }
}

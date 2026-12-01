namespace GridEngine.Core
{
    public interface IAction
    {
        Unit Actor { get; }
        void Execute();
    }
}
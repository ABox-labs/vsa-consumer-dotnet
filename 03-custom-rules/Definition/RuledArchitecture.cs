using ABox.Messages.Messages;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;
using ABox.Vsa.Rules;
using ABox.Vsa.Rules.Concepts;

namespace Ruled.Definition;

public sealed class RuledArchitecture: VsaArchitecture
{
    protected override void DefineRules(RuleBook ruleBook)
    {
        base.DefineRules(ruleBook);
        ruleBook.For<Presenters>().Denies<ICommand>();
    }
}

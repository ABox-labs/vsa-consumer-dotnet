using ABox.Umpire.Architectures;
using ABox.Umpire.Architectures.Relations.Steps;
using ABox.Umpire.Architectures.Rules;
using ABox.Vsa.Presenters;
using ABox.Vsa.Rules;

namespace Ruled.Definition;

public sealed class RuledArchitecture: VsaArchitecture
{
    protected override void DefineRules(RuleBook ruleBook)
    {
        base.DefineRules(ruleBook);
        ruleBook.For<Presenter>().NameEndsWith("Presenter");
    }
}

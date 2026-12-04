using Yarn.Unity;

[System.CodeDom.Compiler.GeneratedCode("YarnSpinner", "3.3.2.0")]
public partial class YarnVariables : Yarn.Unity.InMemoryVariableStorage, Yarn.Unity.IGeneratedVariableStorage {
    // Accessor for Number $reputation
    public float Reputation {
        get => this.GetValueOrDefault<float>("$reputation");
        set => this.SetValue<float>("$reputation", value);
    }

}

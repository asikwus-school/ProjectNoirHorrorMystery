using Yarn.Unity;

[System.CodeDom.Compiler.GeneratedCode("YarnSpinner", "3.3.2.0")]
public partial class YarnVariables : Yarn.Unity.InMemoryVariableStorage, Yarn.Unity.IGeneratedVariableStorage {
    // Accessor for Number $reputation
    /// <summary>
    /// Implicitly declared in C:\Users\isakw\Spelprojekt\Unity\ProjectNoirHorrorMystery\Assets\Dialogs\Monster 1 Day 1.yarn, node ansRelation
    /// </summary>
    public float Reputation {
        get => this.GetValueOrDefault<float>("$reputation");
        set => this.SetValue<float>("$reputation", value);
    }

    // Accessor for Number $NMood
    public float NMood {
        get => this.GetValueOrDefault<float>("$NMood");
        set => this.SetValue<float>("$NMood", value);
    }

    // Accessor for Number $TMood
    public float TMood {
        get => this.GetValueOrDefault<float>("$TMood");
        set => this.SetValue<float>("$TMood", value);
    }

    // Accessor for Number $HMood
    public float HMood {
        get => this.GetValueOrDefault<float>("$HMood");
        set => this.SetValue<float>("$HMood", value);
    }

}

using System.Collections.Generic;
using System.Xml;
using UnityEngine;

namespace Orbit.Macros {
    using Parser;
    using Schema.Attributes;
    using TypeSetters;

    [RequiresProperty("ID")]
    [RequiresProperty("ValueA")]
    [RequiresProperty("ValueB")]
    public class BoolAndMacro : Macro<BoolAndMacro.BoolAndMacroData> {
        public struct BoolAndMacroData {
            public string ID;
            public bool A;
            public bool B;
            public UIValue AValue;
            public UIValue BValue;
        }
        public override string Tag => "BOOL_AND";

        public override Dictionary<string, TypeSetter<BoolAndMacroData>> Setters => new() {
            {"ID", new StringSetter<BoolAndMacroData>((ref BoolAndMacroData data, string value) => data.ID = value) },
            {"A", new BoolSetter<BoolAndMacroData>((ref BoolAndMacroData data, bool value) => data.A = value) },
            {"B", new BoolSetter<BoolAndMacroData>((ref BoolAndMacroData data, bool value) => data.B = value) },
        };

        public override Dictionary<string, TypeSetter<BoolAndMacroData, UIValue>> ValueSetters => new() {
            {"A", new ObjectSetter<BoolAndMacroData, UIValue>((ref BoolAndMacroData data, UIValue value) => data.AValue = value) },
            {"B", new ObjectSetter<BoolAndMacroData, UIValue>((ref BoolAndMacroData data, UIValue value) => data.BValue = value) }
        };

        public override void Execute(XmlNode node, GameObject parent, OrbitRenderData renderData, BoolAndMacroData data) {
            UIValue value = renderData.SetValue(data.ID, data.A && data.B);
            void UpdateValue() {
                value.SetValue(data.AValue.GetValue<bool>() && data.BValue.GetValue<bool>());
            }
            data.AValue.OnChange += UpdateValue;
            data.BValue.OnChange += UpdateValue;
        }
    }
}
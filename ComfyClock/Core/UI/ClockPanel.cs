namespace ComfyClock;

using ComfyLib;

using TMPro;

using UnityEngine;
using UnityEngine.UI;

public sealed class ClockPanel {
  public GameObject Panel { get; private set; }
  public RectTransform RectTransform { get; private set; }
  public TextMeshProUGUI Label { get; private set; }
  public PanelDragger PanelDragger { get; private set; }

  public ClockPanel(Transform parentTransform) {
    Label = CreateLabel(parentTransform);
    Panel = Label.gameObject;
    RectTransform = Label.rectTransform;

    // Sizes the label to its text so that only the text itself can be clicked and dragged.
    Panel.AddComponent<ContentSizeFitter>()
        .SetHorizontalFit(ContentSizeFitter.FitMode.PreferredSize)
        .SetVerticalFit(ContentSizeFitter.FitMode.PreferredSize);

    PanelDragger = Panel.AddComponent<PanelDragger>();
  }

  static TextMeshProUGUI CreateLabel(Transform parentTransform) {
    TextMeshProUGUI label =
        UnityEngine.Object.Instantiate(UnifiedPopup.instance.bodyText, parentTransform, worldPositionStays: false);

    label
        .SetName("ComfyClock")
        .SetRichText(false)
        .SetAlignment(TextAlignmentOptions.Center)
        .SetEnableAutoSizing(false)
        .SetTextWrappingMode(TextWrappingModes.NoWrap)
        .SetOverflowMode(TextOverflowModes.Overflow)
        .SetText(string.Empty);

    label.raycastTarget = true;

    return label;
  }
}

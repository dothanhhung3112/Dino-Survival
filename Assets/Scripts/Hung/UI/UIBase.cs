using DG.Tweening;
using UnityEngine;

public abstract class UIBase<TType> : MonoBehaviour where TType : System.Enum
{
    public abstract TType uiType { get;}

    [SerializeField]protected RectTransform animRect;

    public virtual void Init() { }

    public virtual void Show()
    {
        gameObject.SetActive(true);

        if(animRect != null)
        {
            animRect.localScale = Vector3.zero;
            animRect?.DOScale(1, 0.3f).SetUpdate(true);
        }
    }

    public virtual void Hide()
    {
        gameObject.SetActive(false);
    }

    public TInherit As<TInherit>() where TInherit : UIBase<TType>
    {
        return this as TInherit;
    }
}

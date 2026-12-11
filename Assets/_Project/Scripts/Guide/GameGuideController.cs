using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 가이드 열기, 닫기와 페이지 전환용 컨트롤러
public sealed class GameGuideController : MonoBehaviour
{
    [SerializeField] private GameObject _guidePanel;
    [SerializeField] private GameObject[] _pages;
    [SerializeField] private Button _previousButton;
    [SerializeField] private Button _nextButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private TMP_Text _pageNumberText;

    [Header("Page Background")]
    [SerializeField] private Image _frameImage;
    [SerializeField] private Sprite _firstPageSprite;
    [SerializeField] private Sprite _middlePageSprite;
    [SerializeField] private Sprite _lastPageSprite;

    private GameObject _previousSelection;
    private int _currentPageIndex;
    private bool _isOpen;

    private void OnEnable()
    {
        this.Close();
    }

    private void OnDisable()
    {
        this.Close();
    }

    private void Update()
    {
        if (this._isOpen
            && Keyboard.current != null
            && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            this.Close();
        }
    }

    public void Open()
    {
        if (!this.HasValidReferences())
        {
            Debug.LogError("가이드 패널, 페이지, 버튼과 페이지 번호를 연결하세요.",this);
            return;
        }

        if (!this._isOpen && EventSystem.current != null)
        {
            this._previousSelection = EventSystem.current.currentSelectedGameObject;
        }

        this._currentPageIndex = 0;
        this.RefreshPage();

        this._guidePanel.SetActive(true);
        this._isOpen = true;

        this.SelectCloseButton();
    }

    public void Close()
    {
        bool wasOpen = this._isOpen;

        this._isOpen = false;
        this._currentPageIndex = 0;

        if (this._guidePanel != null)
        {
            this._guidePanel.SetActive(false);
        }

        if (wasOpen && EventSystem.current != null)
        {
            GameObject selection =
                this._previousSelection != null
                && this._previousSelection.activeInHierarchy
                    ? this._previousSelection
                    : null;

            EventSystem.current.SetSelectedGameObject(selection);
        }

        this._previousSelection = null;
    }

    public void ShowPreviousPage()
    {
        if (!this._isOpen || this._currentPageIndex <= 0)
        {
            return;
        }

        this._currentPageIndex--;
        this.RefreshPage();
        this.SelectCloseButton();
    }

    public void ShowNextPage()
    {
        if (!this._isOpen || this._currentPageIndex >= this._pages.Length - 1)
        {
            return;
        }

        this._currentPageIndex++;
        this.RefreshPage();
        this.SelectCloseButton();
    }

    private void RefreshPage()
    {
        bool isFirstPage = this._currentPageIndex == 0;
        bool isLastPage = this._currentPageIndex == this._pages.Length - 1;

        if (isFirstPage)
        {
            this._frameImage.sprite = this._firstPageSprite;
        }
        else if (isLastPage)
        {
            this._frameImage.sprite = this._lastPageSprite;
        }
        else
        {
            this._frameImage.sprite = this._middlePageSprite;
        }

        for (int i = 0; i < this._pages.Length; i++)
        {
            this._pages[i].SetActive(i == this._currentPageIndex);
        }

        this._previousButton.gameObject.SetActive(!isFirstPage);
        this._nextButton.gameObject.SetActive(!isLastPage);

        this._pageNumberText.text =$"{this._currentPageIndex + 1} / {this._pages.Length}";
    }

    private void SelectCloseButton()
    {
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(this._closeButton.gameObject);
        }
    }

    private bool HasValidReferences()
    {
        if (this._guidePanel == null
            || this._previousButton == null
            || this._nextButton == null
            || this._closeButton == null
            || this._pageNumberText == null
            || this._frameImage == null
            || this._firstPageSprite == null
            || this._middlePageSprite == null
            || this._lastPageSprite == null
            || this._pages == null
            || this._pages.Length < 2)
        {
            return false;
        }

        foreach (GameObject page in this._pages)
        {
            if (page == null)
            {
                return false;
            }
        }

        return true;
    }
}
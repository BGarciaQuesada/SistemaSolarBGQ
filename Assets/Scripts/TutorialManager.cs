using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    public GameObject[] pages;
    private int currentPage = 0;

    public GameObject leftArrow;
    public GameObject rightArrow;

    void Start()
    {
        UpdatePages();
    }

    public void NextPage()
    {
        if (currentPage < pages.Length - 1)
        {
            currentPage++;
            UpdatePages();
        }
    }

    public void PreviousPage()
    {
        if (currentPage > 0)
        {
            currentPage--;
            UpdatePages();
        }
    }

    private void UpdatePages()
    {
        for (int i = 0; i < pages.Length; i++)
        {
            pages[i].SetActive(i == currentPage);
        }

        if (leftArrow) leftArrow.SetActive(currentPage > 0);
        if (rightArrow) rightArrow.SetActive(currentPage < pages.Length - 1);
    }

}

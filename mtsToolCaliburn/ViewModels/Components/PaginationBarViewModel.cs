using Caliburn.Micro;
using System;
using System.Collections.ObjectModel;

namespace mtsToolCaliburn.ViewModels.Components
{
    public class PageNumberItem : PropertyChangedBase
    {
        public int PageNumber { get; }
        public string DisplayText { get; }
        public bool IsEllipsis { get; }

        private bool _isCurrent;
        public bool IsCurrent
        {
            get { return _isCurrent; }
            set
            {
                _isCurrent = value;
                NotifyOfPropertyChange(() => IsCurrent);
            }
        }

        public PageNumberItem(int pageNumber, bool isCurrent)
        {
            PageNumber = pageNumber;
            DisplayText = pageNumber.ToString();
            IsEllipsis = false;
            _isCurrent = isCurrent;
        }

        public static PageNumberItem Ellipsis()
        {
            return new PageNumberItem();
        }

        private PageNumberItem()
        {
            PageNumber = -1;
            DisplayText = "...";
            IsEllipsis = true;
            _isCurrent = false;
        }
    }

    /// <summary>
    /// 可复用分页栏组件：负责统计文案、页码计算、上/下一页与指定页跳转。
    /// </summary>
    public class PaginationBarViewModel : PropertyChangedBase
    {
        public event EventHandler PageChanged;

        private int _currentPage = 1;
        public int CurrentPage
        {
            get { return _currentPage; }
            private set
            {
                _currentPage = value;
                NotifyOfPropertyChange(() => CurrentPage);
            }
        }

        private int _pageSize = 10;
        public int PageSize
        {
            get { return _pageSize; }
            private set
            {
                _pageSize = value;
                NotifyOfPropertyChange(() => PageSize);
            }
        }

        private int _totalCount;
        public int TotalCount
        {
            get { return _totalCount; }
            private set
            {
                _totalCount = value;
                NotifyOfPropertyChange(() => TotalCount);
            }
        }

        private int _totalPages = 1;
        public int TotalPages
        {
            get { return _totalPages; }
            private set
            {
                _totalPages = value;
                NotifyOfPropertyChange(() => TotalPages);
            }
        }

        private int _startEntry;
        public int StartEntry
        {
            get { return _startEntry; }
            private set
            {
                _startEntry = value;
                NotifyOfPropertyChange(() => StartEntry);
            }
        }

        private int _endEntry;
        public int EndEntry
        {
            get { return _endEntry; }
            private set
            {
                _endEntry = value;
                NotifyOfPropertyChange(() => EndEntry);
            }
        }

        public bool CanPreviousPage
        {
            get { return CurrentPage > 1; }
        }

        public bool CanNextPage
        {
            get { return CurrentPage < TotalPages; }
        }

        public ObservableCollection<PageNumberItem> PageNumbers { get; } = new ObservableCollection<PageNumberItem>();

        public void ResetToFirstPage()
        {
            CurrentPage = 1;
        }

        public void Update(int totalCount, int pageSize, int currentPage)
        {
            TotalCount = totalCount < 0 ? 0 : totalCount;
            PageSize = pageSize;

            if (TotalCount == 0)
            {
                TotalPages = 1;
                CurrentPage = 1;
                StartEntry = 0;
                EndEntry = 0;
            }
            else if (PageSize <= 0)
            {
                TotalPages = 1;
                CurrentPage = 1;
                StartEntry = 1;
                EndEntry = TotalCount;
            }
            else
            {
                TotalPages = (int)Math.Ceiling((double)TotalCount / PageSize);
                if (currentPage < 1) currentPage = 1;
                if (currentPage > TotalPages) currentPage = TotalPages;
                CurrentPage = currentPage;

                StartEntry = (CurrentPage - 1) * PageSize + 1;
                EndEntry = Math.Min(CurrentPage * PageSize, TotalCount);
            }

            RebuildPageNumbers();
            NotifyOfPropertyChange(() => CanPreviousPage);
            NotifyOfPropertyChange(() => CanNextPage);
        }

        public void PreviousPage()
        {
            if (CanPreviousPage)
            {
                GoToPage(CurrentPage - 1);
            }
        }

        public void NextPage()
        {
            if (CanNextPage)
            {
                GoToPage(CurrentPage + 1);
            }
        }

        public void SelectPage(PageNumberItem item)
        {
            if (item == null || item.IsEllipsis || item.PageNumber == CurrentPage)
            {
                return;
            }

            GoToPage(item.PageNumber);
        }

        private void GoToPage(int page)
        {
            if (page < 1 || page > TotalPages || page == CurrentPage)
            {
                return;
            }

            CurrentPage = page;
            EventHandler handler = PageChanged;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private void RebuildPageNumbers()
        {
            PageNumbers.Clear();
            if (TotalPages <= 7)
            {
                for (int i = 1; i <= TotalPages; i++)
                {
                    PageNumbers.Add(new PageNumberItem(i, i == CurrentPage));
                }
                return;
            }

            PageNumbers.Add(new PageNumberItem(1, CurrentPage == 1));

            int start = Math.Max(2, CurrentPage - 1);
            int end = Math.Min(TotalPages - 1, CurrentPage + 1);

            if (start > 2)
            {
                PageNumbers.Add(PageNumberItem.Ellipsis());
            }

            for (int i = start; i <= end; i++)
            {
                PageNumbers.Add(new PageNumberItem(i, i == CurrentPage));
            }

            if (end < TotalPages - 1)
            {
                PageNumbers.Add(PageNumberItem.Ellipsis());
            }

            PageNumbers.Add(new PageNumberItem(TotalPages, CurrentPage == TotalPages));
        }
    }
}

#include <bits/stdc++.h>
#include <windows.h>
using namespace std;

int main()
{
	srand((unsigned)time(0));
	HINSTANCE hShell = LoadLibrary("shell32.dll");
	if (!hShell) return 1;
	ShowWindow(GetConsoleWindow(), SW_HIDE);
	HDC hdc = GetWindowDC(GetDesktopWindow());
	int screenWidth = GetSystemMetrics(SM_CXSCREEN);
	int screenHeight = GetSystemMetrics(SM_CYSCREEN);	
	DWORD start = GetTickCount();
	while (GetTickCount() - start < 8000)
	{
		int x = rand() % (screenWidth - 32);
		int y = rand() % (screenHeight - 32);
		int iconId = rand() % 256;
		HICON hIcon = LoadIcon(hShell, MAKEINTRESOURCE(iconId));
		if (hIcon)
		{
			DrawIcon(hdc, x, y, hIcon);
		}
		
		Sleep(20);
	}
	ReleaseDC(GetDesktopWindow(), hdc);
	FreeLibrary(hShell);
	
	return 0;
}


# Material Switcher

화살표 버튼으로 VRChat 아바타의 머리 색을 바꾸고 Unity의 Scene 뷰에서 바로 확인할 수 있는 에디터 확장입니다. Unity 2022.3 이상을 대상으로 하며 VRChat SDK나 lilAvatarUtils 없이 사용할 수 있습니다.

[설치](#설치) · [사용 방법](#사용-방법) · [릴리스](#릴리스)

[日本語](README.md) · [English](README.en.md) · [한국어](README.ko.md)

## 설치

**Git URL** — `Window > Package Manager`에서 `+` 메뉴의 `Add package from git URL...`을 선택하고 다음 URL을 입력합니다.

```text
https://github.com/Harukoto-Project/material-switcher.git
```

**Unity Package** — [GitHub Releases](https://github.com/Harukoto-Project/material-switcher/releases)에서 `.unitypackage`를 내려받아 `Assets > Import Package > Custom Package...`로 가져옵니다.

한 프로젝트에서는 한 가지 설치 방법만 사용하세요.

## 사용 방법

1. Hierarchy에서 아바타나 헤어 오브젝트를 선택하고 `Tools > Material Switcher`를 엽니다. 대상을 변경하려면 다른 오브젝트를 선택하고 `선택 항목 사용`을 누릅니다.
2. Project 창에서 머티리얼 폴더를 지정하고 `Renderer`와 슬롯을 선택합니다. 하위 폴더의 `.mat` 파일도 목록에 표시됩니다.
3. `←` / `→` 또는 드롭다운으로 머티리얼을 바꿉니다. 선택한 슬롯에 즉시 반영되며 Unity의 Undo로 되돌릴 수 있습니다. 변경을 유지하려면 씬이나 프리팹을 저장합니다.

`Language`에서 일본어, 영어, 한국어, 중국어 간체, 중국어 번체(대만)를 선택할 수 있습니다.

## 릴리스

브랜치에 푸시하면 GitHub Actions가 `.unitypackage`를 만들어 릴리스 초안에 첨부합니다. 초안의 이름과 태그에는 커밋 SHA의 앞 8자리를 사용합니다. 초안을 게시하면 Releases 페이지에서 패키지를 내려받을 수 있습니다.

[기여 안내](CONTRIBUTING.md) · [Apache License 2.0](LICENSE)

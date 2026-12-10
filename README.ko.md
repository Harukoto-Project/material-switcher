# Material Switcher

화살표 버튼으로 VRChat 아바타의 머리 색을 바꾸고 Unity의 Scene 뷰에서 바로 확인할 수 있는 에디터 확장입니다. Unity 2022.3 이상을 대상으로 하며 VRChat SDK나 lilAvatarUtils 없이 사용할 수 있습니다.

[설치](#설치) · [사용 방법](#사용-방법) · [릴리스](#릴리스)

[日本語](README.md) · [English](README.en.md) · [한국어](README.ko.md)

## 설치

**VCC / ALCOM** — VCC의 `Settings > Packages` 또는 ALCOM의 `Packages`에서 `Add Repository`를 누르고 아래 URL을 입력합니다. 프로젝트의 패키지 관리 화면에서 **Material Switcher**를 추가합니다.

```text
https://raw.githubusercontent.com/Harukoto-Project/material-switcher/vpm/index.json
```

**Git URL** — `Window > Package Manager`에서 `+` 메뉴의 `Add package from git URL...`을 선택하고 다음 URL을 입력합니다.

```text
https://github.com/Harukoto-Project/material-switcher.git
```

**저장소 추가용 Unity Package** — [Material-Switcher-Repository.unitypackage](https://raw.githubusercontent.com/Harukoto-Project/material-switcher/vpm/Material-Switcher-Repository.unitypackage)를 가져옵니다. `Add to VCC` 또는 `Add to ALCOM`을 누르고 앱에서 확인합니다. `Harukoto Project > Add Material Switcher Repository`로 설치 창을 다시 열 수 있습니다. 이후 VCC 또는 ALCOM에서 **Material Switcher**를 추가합니다.

한 프로젝트에 도구를 설치할 때는 VPM과 Git URL 중 하나를 사용합니다. 이전 독립 실행용 `.unitypackage`에서 이전하는 경우 Unity에서 기존 `Assets/MaterialSwitcher` 폴더를 먼저 제거합니다.

## 사용 방법

1. Hierarchy에서 아바타나 헤어 오브젝트를 선택하고 `Harukoto Project > Material Switcher`를 엽니다. 대상을 변경하려면 다른 오브젝트를 선택하고 `선택 항목 사용`을 누릅니다.
2. 렌더러마다 한 행에 머티리얼 필드가 나열됩니다. 같은 머티리얼 에셋은 처음 사용하는 행에 한 번만 표시되며, `×N`은 사용하는 슬롯 수입니다. 필드를 클릭해 Unity의 기본 선택 창을 열거나, 머티리얼을 드래그하여 교체합니다.
3. 체크한 렌더러가 없으면 해당 머티리얼을 사용하는 모든 슬롯이 바뀝니다. 특정 렌더러로 제한하려면 행 왼쪽이나 `렌더러 필터링`의 체크박스를 사용합니다.
4. 머티리얼 폴더를 지정하면 하위 폴더의 `.mat` 파일까지 `←` / `→`나 드롭다운으로 전환할 수 있습니다. Unity의 Undo로 변경을 되돌릴 수 있습니다. 변경을 유지하려면 씬이나 프리팹을 저장합니다.

`Language`에서 일본어, 영어, 한국어, 중국어 간체, 중국어 번체(대만)를 선택할 수 있습니다.

## 릴리스

브랜치에 푸시하면 GitHub Actions가 저장소 추가용 `.unitypackage`를 만들어 릴리스 초안에 첨부합니다. 초안의 이름과 태그에는 커밋 SHA의 앞 8자리를 사용합니다. 새 `package.json` 버전을 `main`에 푸시하면 VPM 저장소에 추가됩니다.

[기여 안내](CONTRIBUTING.md) · [Apache License 2.0](LICENSE)

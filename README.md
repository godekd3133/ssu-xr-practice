# ssu-xr-practice

Unity XR Interaction Toolkit으로 VR 실습을 해 본 학습 저장소입니다. 코스 제공 에셋 위에서 VR 방 씬을 만들고, 오브젝트 회전 스크립트 두 개를 직접 작성했습니다.

## 소개

- 커밋은 2025-09-02(`Initial commit`), 2025-09-22(`Imported Game`), 2025-09-23(`Class 4 Weeks`) 3건입니다. 저장소 설명은 없습니다.
- 커밋 메시지 `Class 4 Weeks`로 보아 수업 실습용으로 보이나, 과목명은 저장소에서 확인되지 않습니다.
- 대부분은 외부에서 받은 코스 자료입니다. 코스 제공 라이브러리(`Assets/_Course Library`)와, 단계별 과제 3개(`01_Architecture`, `02_3DPainting`, `03_Training`)의 "고쳐야 하는" 프로토타입 씬(`*_Prototype_Broken.unity`)이 들어 있습니다. 직접 쓴 코드는 `Rotate.cs`, `RotateManager.cs` 두 파일뿐입니다.

## 핵심 구현

### 직접 작성한 스크립트

```csharp
// Rotate.cs
void Update() { transform.Rotate(Vector3.up, 20f * Time.time); }

// RotateManager.cs
public RotateObject ob;
void Start() { ob.SetIsRotating(true); }
```

- `RotateManager`: 코스 라이브러리의 `RotateObject`(`Sensitivity x speed` 값으로 오브젝트를 회전시키는 컴포넌트)를 인스펙터에서 받아 시작하자마자 `SetIsRotating(true)`로 회전을 켭니다.
- `Rotate`: 오브젝트를 Y축으로 회전시키는 단순 스크립트입니다. 다만 매 프레임 적용하는 각도에 `Time.time`이 곱해져 있어 시간이 지날수록 회전이 빨라집니다. 일정 속도로 돌리려면 `20f * Time.deltaTime`이어야 합니다.

### 코스 제공 에셋을 이용한 구성

- 씬: `VRRoom.unity`, `Create-with-VR-Starter-Scene.unity`. XR Interaction Manager, 좌/우 컨트롤러, Camera Offset 구성이 들어 있는 VR 방입니다.
- `_Course Library/Scripts/`의 구성: `Actions`(회전, 이동, 소리 재생, 오브젝트 생성, 텔레포트, 진동 등 40여 개), `Conditions`(`OnButtonPress`, `OnCollision`, `OnTrigger`, `OnTimedInterval` 등), `Controls`(`XRButton`, `XRKnob`, `XRLever`, `XRSlider`, `XRJoystick`)처럼 "조건이 맞으면 동작을 실행"하는 이벤트 조립용 스크립트입니다.
- XR 설정: XR Plugin Management, OpenXR, Oculus 로더 설정 파일과 XR Interaction Toolkit 2.0.2 샘플(Starter Assets, XR Device Simulator)이 있습니다.

## 프로젝트 구조

| 경로 | 내용 |
| --- | --- |
| `Assets/Rotate.cs`, `Assets/RotateManager.cs` | 직접 작성한 스크립트 |
| `Assets/Scenes/` | `VRRoom`, `Create-with-VR-Starter-Scene` |
| `Assets/_Course Library/` | 코스 제공 스크립트, 프리팹, 에셋 (외부 자료) |
| `Assets/Challenges/` | 단계별 과제 3종의 프로토타입 씬과 프리팹 (외부 자료) |
| `Assets/Samples/`, `Assets/XR/`, `Assets/XRI/` | XR Interaction Toolkit 샘플, XR 로더/설정 |
| `Assets/Settings/` | URP 에셋과 렌더러 설정 |

## 기술 스택

- Unity 2022.3.50f1 (`ProjectSettings/ProjectVersion.txt`), C#
- XR Interaction Toolkit 2.6.4, XR Plugin Management 4.4.0, OpenXR 1.14.3, Oculus XR Plugin 4.5.1, Universal Render Pipeline 14.0.12 (`Packages/manifest.json`)

## 실행 방법

1. Unity Hub에서 Unity 2022.3.50f1을 설치합니다.
2. 저장소를 프로젝트 폴더로 열고 `Assets/Scenes/VRRoom.unity`를 엽니다.
3. 헤드셋을 쓰려면 XR 장치(OpenXR 또는 Oculus 로더 대상)가 필요합니다. 장치가 없으면 `XR Device Simulator` 샘플로 에디터에서 조작해 볼 수 있습니다.

## 현재 상태

수업 실습용 학습 저장소이며 2025-09-23 이후 갱신이 없습니다. `_Course Library`와 `Challenges`는 외부에서 제공받은 자료로 보이며 원 제공처의 이용 조건이 적용됩니다. 이 문서는 당시 환경(Unity 2022.3.50f1) 기준으로 코드와 파일 구성을 읽고 정리한 것이며, 현재 환경에서 다시 열어 확인하지는 않았습니다.

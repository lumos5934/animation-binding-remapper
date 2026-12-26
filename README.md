# AnimationBindingRemapper

AnimationBindingRemapper는 `AnimationClip`의 바인딩 경로를 다른 오브젝트 경로로 일괄 변경하는 에디터 툴입니다. 오브젝트의 이름이나 계층 구조가 바뀌어 애니메이션이 대상을 찾지 못할 때, 지정한 오브젝트와 하위 오브젝트의 바인딩을 새 경로로 옮깁니다.


<br>
<br>


## Usage

<img width="406" height="319" alt="image" src="https://github.com/user-attachments/assets/bcf08c34-5dc4-4ada-b362-72eede1aa111" />
<br>

`Tools > Animation Binding Remapper` 메뉴에서 창을 열고, `AnimationClip`과 기존 오브젝트, 새 오브젝트를 지정한 뒤 `Apply` 버튼을 누릅니다. Project 창에서 `AnimationClip`을 선택하면 자동으로 등록됩니다.
<br>

바인딩 경로는 각 오브젝트의 최상위 부모를 기준으로 계산하므로, `Animator`가 최상위 오브젝트에 있는 계층에서 사용합니다.

변경 후 경로에 같은 프로퍼티의 바인딩이 이미 존재하면, 충돌 목록을 출력하고 전체 작업을 취소합니다.


<br>
<br>


## API

### AnimationBindingRemapperWindow

**`clip`** : 바인딩 경로를 변경할 AnimationClip. <br>
**`oldObject`** : 기존 바인딩 경로에 해당하는 오브젝트. <br>
**`newObject`** : 새 바인딩 경로에 해당하는 오브젝트. <br>

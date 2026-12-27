# japan

Unity 6000.4.1f1, Built-in Render Pipeline. 주 작업 방식은 모바일 클라우드 세션이며 Unity 에디터를 쓸 수 없다.

- 오브젝트 생성과 배치는 C# 코드로 한다. 씬·프리팹 YAML은 직접 고치지 않는다.
- 새 `.cs` 파일의 `.meta`는 Unity가 만든다. 직접 만들지 않는다. 단, 씬이나 프리팹에서 참조해야 하는 경우에는 코드에서 `AddComponent`로 붙인다.
- `main`에 반영되면 GitHub Actions가 WebGL로 빌드해 GitHub Pages에 배포한다. 작업 브랜치는 merge해야 배포된다.

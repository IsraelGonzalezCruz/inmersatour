# Guía de contribución — InmersaTour

Gracias por construir InmersaTour 🥽. Para que el repo se mantenga limpio y profesional, seguimos estas reglas.

## 🌿 Estrategia de ramas
| Rama | Para qué |
|------|----------|
| `main` | **Siempre estable y demostrable.** Protegida: solo entra vía Pull Request. |
| `develop` | Integración del equipo. De aquí salen y entran las features. |
| `feature/<nombre>` | Una rama por tarea (ej. `feature/gaze-teleport`, `feature/firebase-leads`). |

**Flujo:** `feature/*` → PR a `develop` → (cuando todo funciona) `develop` → PR a `main`.

## ✍️ Convención de commits
`tipo: descripción breve en presente`

Tipos: `feat` (nueva función) · `fix` (arreglo) · `docs` · `refactor` · `chore` (config/limpieza).
> Ej: `feat: teletransporte por mirada en el recorrido VR`

## 🔀 Pull Requests
- PR pequeño y enfocado, con descripción clara (usa la plantilla).
- Al menos **1 revisión** de otro integrante antes de hacer merge.
- No mezcles features no relacionadas en el mismo PR.

## ⚙️ Setup del entorno
1. **Unity 6000.0.36f1** (mismo que el equipo).
2. `git lfs install` (los modelos/video pesados van en Git LFS).
3. Clona y abre la carpeta `unity/` en Unity Hub.

## 🚫 Qué NO se sube
- Builds (`.apk`, `.aab`), `Library/`, `Temp/`.
- **Secretos**: `google-services.json`, keystores, `.env`. (Ya están en `.gitignore`.)

## 🎨 Marca
Respeta la identidad: navy `#101D33` + oro `#C8A24A`. Logo y banner en `assets/`.

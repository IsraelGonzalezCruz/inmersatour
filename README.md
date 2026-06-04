<p align="center">
  <img src="assets/banner.svg" alt="InmersaTour" width="100%">
</p>

<h1 align="center">InmersaTour</h1>
<p align="center"><strong>Recorridos inmobiliarios inmersivos en Realidad Virtual y Aumentada.</strong><br>
Convierte cualquier propiedad en una experiencia que el cliente <em>vive</em>, desde su celular.</p>

<p align="center">
  <img alt="status"   src="https://img.shields.io/badge/estado-MVP%20en%20desarrollo-C8A24A?style=flat-square">
  <img alt="platform" src="https://img.shields.io/badge/plataforma-Android%20%C2%B7%20Cardboard-101D33?style=flat-square">
  <img alt="engine"   src="https://img.shields.io/badge/Unity-6000.0%20LTS-101D33?style=flat-square">
  <img alt="tech"     src="https://img.shields.io/badge/VR%20%2B%20AR-Vuforia%20%C2%B7%20Firebase-1C3052?style=flat-square">
  <img alt="license"  src="https://img.shields.io/badge/licencia-Propietaria-A9842F?style=flat-square">
</p>

---

## 🎯 Qué es
**InmersaTour** convierte cualquier propiedad en una **experiencia inmersiva**: el cliente **recorre la casa en VR** (con un visor Cardboard y su propio celular) y la ve **cobrar vida en AR** apuntando a un flyer. Sin maquetas, sin traslados, sin cascos caros.

## 🧩 El problema
- Vender o rentar un inmueble depende de **visitas físicas**: lentas, costosas y limitadas por la distancia.
- Las fotos y videos **no transmiten el espacio** — el cliente no "siente" la propiedad.
- Las soluciones VR actuales exigen **hardware caro** (cascos de $10,000 MXN+).

## 💡 La solución
| | |
|---|---|
| 🥽 **Recorrido VR** | El cliente se pone un Cardboard (~$150 MXN) y **camina la propiedad** con la mirada. |
| 📲 **Gancho AR** | Apunta el celular a un flyer y el inmueble **aparece en 3D** sobre el papel. |
| ☁️ **Nube en tiempo real** | Precio, m², info por habitación y **captura de prospectos (leads)** al instante. |
| 💸 **Costo casi nulo** | Corre en cualquier teléfono Android. Sin hardware especializado. |

## ⚙️ Cómo funciona
```
Flyer (AR)  →  "Ver recorrido"  →  Pantalla de instrucciones  →  Recorrido VR
                                                                  (mirada: teletransporte + hotspots de info)
                                                                        →  Agendar interés  →  Lead guardado en la nube
```

## 🛠️ Stack tecnológico
`Unity 6 (URP)` · `Google Cardboard XR` · `Vuforia (AR)` · `Firebase (Realtime DB + Firestore)` · `C# multihilo` · `Android`

## 🗺️ Roadmap
- [x] Validación de mecánicas — gaze, teletransporte, hotspots, AR y nube
- [ ] **MVP demo** — 1 propiedad recorrible (VR + AR) · _en curso_
- [ ] Piloto con 1–2 inmobiliarias
- [ ] Panel web para que el agente suba sus propias propiedades
- [ ] Catálogo multi-propiedad + analítica de leads

## 👥 Equipo
| | Rol | GitHub |
|---|---|---|
| **Israel González** | Producto · Escena 3D · UI · Producción | [@IsraelGonzalezCruz](https://github.com/IsraelGonzalezCruz) |
| **Leonardo Méndez** | VR & Interacción | [@LeonardoMendez-FI](https://github.com/LeonardoMendez-FI) |
| **Ximena Mijangos** | Datos · Nube · AR | <!-- TODO: @usuario --> [@Ximena Sarai Mijangos Chávez](https://github.com/ximeholic) |

## 📈 Modelo de negocio
**B2B** a inmobiliarias y desarrolladoras: **$2,000–5,000 MXN por propiedad** o **retainer mensual** por catálogo. Software reutilizable → **margen alto y costo marginal casi nulo**.

## 📬 Contacto / Inversión
¿Te interesa **invertir** o lanzar un **piloto**? Escríbenos: **contacto@inmersatour.studio** <!-- TODO: correo real -->

## 📁 Estructura del repositorio
```
inmersatour/
├── unity/        # Proyecto Unity (app VR/AR)
├── docs/         # Negocio, storyboard y pitch
├── assets/       # Logo, banner y capturas
├── .github/      # Plantillas de Issues/PR + CI
├── README.md
└── LICENSE
```

## 📄 Licencia
**Propietario — Todos los derechos reservados.** El código es visible con fines de demostración; su uso requiere permiso. Ver [LICENSE](LICENSE).

<p align="center"><sub>© 2026 InmersaTour · Hecho con 🥽 por González · Méndez · Mijangos</sub></p>

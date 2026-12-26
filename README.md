# Calculadora3D 🖨️🧮

**Calculadora3D** es una aplicación desarrollada en C# diseñada para calcular de forma precisa los costes, tiempos y parámetros de impresiones 3D.

---

## 📌 Características

* **Cálculo de costes de impresión:** Basado en el consumo de filamento (gramos), tiempo de máquina, tarifa eléctrica, mantenimiento y amortización.
* **Cálculo por lotes (Coste por pieza):** Permite desglosar el coste unitario real cuando se imprimen varias piezas en una misma bandeja.
* **Ajustes personalizados:** Configuración de costes horarios y tarifa por gramo totalmente editables.
* Interfaz sencilla, limpia y optimizada para el flujo de trabajo diario.

---

## 📝 Historial de Cambios (Changelog)

### ✨ [v0.0.3] - Cálculo en vivo y mejoras
* **Novedades:**
  * Cálculo automático mientras se escribe y al pulsar **Enter**.
  * La configuración se guarda en `%AppData%\Altf4-Studio\Calculadora3D`, así no se pierde al mover o reemplazar la app.
  * Icono de ALT-F4 Studio.
* **Correcciones:**
  * Los decimales se pueden escribir con coma o con punto.
  * Las tarifas con tres decimales (0,018) ya no se redondean.
  * Las tarifas guardadas se muestran desde que se abre la app.
  * Los campos arrancan vacíos y se rechazan los valores negativos.

### 🚀 [v0.0.2] - Multi-Pieza y Cálculo por Lotes
* **Novedades:**
  * Añadida la función para indicar la **cantidad de piezas** impresas en la misma placa.
  * Cálculo automático del **Coste por Pieza (unitario)** en paralelo al Coste Total de Producción.
  * Ajustes de UI para mostrar de forma diferenciada el gasto global de la placa frente al de cada unidad.

### 📦 [v0.0.1] - Versión Inicial
* **Novedades:**
  * Primera versión funcional de la calculadora.
  * Cálculo básico de costes según peso de filamento, tiempo de impresión, electricidad, mantenimiento y amortización.
  * Panel de configuración para guardar tarifas personalizadas.
  * Interfaz de usuario intuitiva desarrollada en C#.

---

## 🚀 Requisitos e Instalación

1. Descarga y extrae el archivo `.zip` de la última *Release*.
2. Ejecuta directamente `Calculadora3D.exe` (no requiere instalación previa, pero sí tener [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0)).

---

## 📄 Licencia y Condiciones de Uso

Este proyecto es de **código abierto pero no comercial**. Puedes usarlo, descargarlo, adaptarlo y compartirlo libremente para tu uso personal o privado. 

Queda expresamente prohibida su venta, comercialización o cualquier uso del software con fines de lucro directos o indirectos.

El proyecto se distribuye bajo la licencia **Creative Commons Atribución-NoComercial 4.0 Internacional (CC BY-NC 4.0)**.

### 📋 Términos clave:
* **Atribución (BY):** Debes reconocer la autoría original del proyecto (TheNaex).
* **No Comercial (NC):** No puedes utilizar este material para una finalidad comercial ni para venderlo a terceros.
* **Uso Privado:** Libre para estudiantes, hobbystas y makers para uso propio.

Para ver una copia completa de esta licencia, visita [CC BY-NC 4.0 License](https://creativecommons.org/licenses/by-nc/4.0/deed.es).

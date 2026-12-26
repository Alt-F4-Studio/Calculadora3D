# Calculadora3D

App de escritorio (C#, Windows Forms, .NET 10) que calcula el coste de impresiones 3D.
Responder y escribir los mensajes de commit en español.

## Estructura

El proyecto está en la subcarpeta `Calculadora3D/`:

- `CalculadoraCostes.cs`: fórmulas y tarifas por defecto.
- `GestorConfiguracion.cs`: carga y guarda `config.json` en `%AppData%\Altf4-Studio\Calculadora3D\` (las apps de Altf4-Studio guardan sus datos en `%AppData%\Altf4-Studio\<App>\`). Si no existe, lo migra desde la carpeta del `.exe`.
- `Numeros.cs`: lectura de decimales y formato de tarifas.
- `Form1.cs` y `Form1.Designer.cs`: ventana principal. El cálculo está en `Form1.cs` y se actualiza mientras se escribe.
- `Recursos/`: logo de ALT-F4 Studio (`logo.ico`: icono del programa; no se muestra dentro de la ventana).
- `FormConfiguracion.cs`: ventana de tarifas, con la interfaz creada a mano en el mismo archivo.

## Compilar

```powershell
dotnet build "Calculadora3D\Calculadora3D.csproj"
```

## Publicar

Ruta de publicación: `C:\Users\isatu\Desktop\Calculadora`

```powershell
dotnet publish "Calculadora3D\Calculadora3D.csproj" -c Release -o "C:\Users\isatu\Desktop\Calculadora"
```

- La publicación depende del framework: el PC de destino necesita .NET 10 Desktop Runtime.
- Las tarifas reales del usuario están en `%AppData%\Altf4-Studio\Calculadora3D\config.json` (o todavía en esa carpeta, si no se ha abierto la versión nueva). No sobrescribirlas ni borrarlas.
- Cerrar la app antes de publicar para que el `.exe` no esté bloqueado.

## Decimales

- Leer los números con `Numeros.TryLeer`: acepta coma o punto y no admite separador de miles ni negativos.
- Mostrar las tarifas con `Numeros.FormatearTarifa` para no redondear valores como `0,018`.

## Git

- `bin/`, `obj/` y `.vs/` están excluidas en `.gitignore`: no añadirlas al repositorio.
- En `main` y en commits antiguos todavía están versionadas, así que cambiar a ellos puede sobrescribir esos archivos.

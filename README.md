# MusaArrastre
In art and technical drawing, the unintentional smudging of paper caused by the rubbing of one's hand is called "dragging" (or simply smudging by friction).


# dotnet 

dotnet new
dotnet add 
dotnet build

# Pasos para replicar el proyecto

Requisito: SDK de .NET 11 (se comprueba con `dotnet --list-sdks`).
Todos los comandos se ejecutan desde la raíz, la carpeta `MusaArrastre`.

## Paso 1: el vacío

Crear la carpeta raíz y entrar en ella.

```bash
mkdir MusaArrastre
cd MusaArrastre
```

## Paso 2: la solución vacía

La solución es una lista de proyectos que compilan juntos. Se crea en formato `.slnx` (XML legible) y está vacía a propósito.

```bash
dotnet new sln -n MusaArrastre --format slnx
```

## Paso 3: el proyecto de consola

```bash
dotnet new console -n Musa.Demo -o src/Musa.Demo --framework net11.0
```

$ dotnet sln MusaDemo.slnx add src/Musa.Demo/Musa.Demo.csproj

## Paso 4: agregar el proyecto a la solución

Va antes de compilar: si la solución está vacía, `dotnet build` no compila el proyecto.

```bash
dotnet sln add src/Musa.Demo
dotnet sln list
```

## Paso 5: compilar

```bash
dotnet build
```

## Paso 6: ejecutar

`--project` recibe la carpeta que contiene el `.csproj`. Con `.` o `..` falla, porque ahí no hay ningún proyecto.

```bash
dotnet run --project src/Musa.Demo
```

Resultado esperado:

```text
Hello, World!
```

# Notas

en c# -> top-level statements (instrucciones de nivel superior) son una funcion introducida en c# que te permite escribir codigo ejecutble de tu programa directamente en el archivo, sin tener que declarar manual mente una clase program ni un metodo main, generalmente
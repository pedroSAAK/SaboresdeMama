# Guía Rápida: Configurar Firebase

## Opción 1: Configuración Simple (Recomendada para Desarrollo)

### Paso 1: Crear Proyecto en Firebase

1. Ve a https://console.firebase.google.com/
2. Haz clic en **"Agregar proyecto"** o **"Crear un proyecto"**
3. Ingresa un nombre para tu proyecto (ej: "SaboresdeMama")
4. Acepta los términos y haz clic en **"Continuar"**
5. Desactiva Google Analytics (opcional) y haz clic en **"Crear proyecto"**
6. Espera a que se cree el proyecto y haz clic en **"Continuar"**

### Paso 2: Habilitar Firestore Database

1. En el menú lateral izquierdo, haz clic en **"Firestore Database"**
2. Haz clic en **"Crear base de datos"**
3. Selecciona **"Iniciar en modo de prueba"** (para desarrollo)
4. Elige una ubicación cercana (ej: "us-central" o "southamerica-east1")
5. Haz clic en **"Habilitar"**

### Paso 3: Obtener el Project ID

1. En Firebase Console, haz clic en el ícono de **⚙️ Configuración** (arriba a la izquierda)
2. Selecciona **"Configuración del proyecto"**
3. En la sección **"General"**, encontrarás el **"ID del proyecto"**
4. **Copia este ID** (ej: "saboresdemama-12345")

### Paso 4: Configurar Reglas de Seguridad (Solo para Desarrollo)

1. Ve a **"Firestore Database"** → **"Reglas"**
2. Reemplaza las reglas con esto (SOLO PARA DESARROLLO):

```javascript
rules_version = '2';
service cloud.firestore {
  match /databases/{database}/documents {
    match /{document=**} {
      allow read, write: if true;  // Permite todo en desarrollo
    }
  }
}
```

3. Haz clic en **"Publicar"**

⚠️ **ADVERTENCIA**: Estas reglas permiten acceso público. Solo úsalas para desarrollo.

### Paso 5: Configurar en la Aplicación

1. Abre el archivo `MauiProgram.cs`
2. Busca la sección donde dice `// Configurar Firebase`
3. Descomenta y modifica estas líneas:

```csharp
// Configurar Firebase
FirebaseService.Configure(
    projectId: "TU_PROJECT_ID_AQUI"  // Reemplaza con tu Project ID
);
```

**Ejemplo:**
```csharp
FirebaseService.Configure(
    projectId: "saboresdemama-12345"
);
```

4. Guarda el archivo y recompila la aplicación

## Opción 2: Configuración con Autenticación (Más Segura)

Si quieres usar autenticación OAuth2:

### Paso 1-4: Igual que la Opción 1

### Paso 5: Obtener Token de Acceso

1. Ve a https://console.cloud.google.com/
2. Selecciona tu proyecto de Firebase
3. Ve a **"APIs y servicios"** → **"Credenciales"**
4. Haz clic en **"Crear credenciales"** → **"ID de cliente de OAuth 2.0"**
5. Configura según tus necesidades
6. Copia el **Client ID** y **Client Secret**

### Paso 6: Configurar en la Aplicación

```csharp
FirebaseService.Configure(
    projectId: "TU_PROJECT_ID",
    accessToken: "TU_TOKEN_OAUTH2"  // Opcional
);
```

## Verificar que Funciona

1. Ejecuta la aplicación
2. Intenta iniciar sesión con:
   - Usuario: `admin`
   - Contraseña: `admin123`
3. Si funciona, verás que se crean automáticamente los usuarios en Firestore

## Estructura de Datos en Firestore

La aplicación creará automáticamente estas colecciones:

- **usuarios**: Usuarios del sistema
- **productos**: Productos disponibles
- **recetas**: Recetas del recetario
- **pedidos**: Pedidos realizados
- **ventas**: Ventas completadas

## Solución de Problemas

### Error: "Debes configurar el Project ID"
- Verifica que hayas llamado `FirebaseService.Configure()` con un Project ID válido
- Asegúrate de que el Project ID no tenga espacios ni caracteres especiales

### Error: "Error al comunicarse con Firebase"
- Verifica que Firestore esté habilitado en tu proyecto
- Verifica que las reglas de seguridad permitan acceso
- Verifica que el Project ID sea correcto

### No se crean los usuarios automáticamente
- Verifica las reglas de seguridad de Firestore
- Asegúrate de que permitan escritura

## Notas Importantes

- **Para desarrollo**: Usa la Opción 1 (más simple)
- **Para producción**: Configura reglas de seguridad apropiadas y usa autenticación
- **Seguridad**: Nunca subas tu Project ID o tokens a repositorios públicos sin protección



using MudBlazor;
using SistemaLicencias.SHARED.DTOs;
using SISFRONT.Components.Dialogs;
using System.Text.Json;
using Microsoft.JSInterop;


namespace SISFRONT.Components.Pages {
    public partial class Login {
        private MudForm _form;
        private LoginDTO log = new();
        private string debugLog = "";
        private string _ipCliente = "Obteniendo IP...";


        private async Task LoginUsuario()
        {
            await _form.Validate();

            if (!_form.IsValid)
                return;

            IDialogReference loadingDialog = null;

            try
            {
                var parameters = new DialogParameters
        {
            { "LoadingMessage", "Validando credenciales..." },
            { "SecondaryMessage", "Espere un momento mientras verificamos." }
        };

                var options = new DialogOptions
                {
                    CloseButton = false,
                    BackdropClick = false
                };

                loadingDialog = dialogS.Show<DialogLoading>("", parameters, options);

                await Task.Delay(150);

                var respuesta = await JS.InvokeAsync<JsonElement>(
                    "autenticarSISFRONT",
                    log.user,
                    log.pass
                );

                bool autenticado = respuesta.GetProperty("ok").GetBoolean();

                string json = respuesta.GetProperty("body").GetString() ?? "";

                if (!autenticado)
                {
                    string mensaje = "No se pudo autenticar.";

                    try
                    {
                        using var documento = JsonDocument.Parse(json);

                        if (documento.RootElement.TryGetProperty("mensaje", out var mensajeJson))
                        {
                            mensaje = mensajeJson.GetString() ?? mensaje;
                        }
                    }
                    catch
                    {
                        if (!string.IsNullOrWhiteSpace(json))
                            mensaje = json;
                    }

                    loadingDialog?.Close();

                    await dialogS.ShowMessageBox("Acceso denegado", mensaje, "OK");
                    return;
                }

                var result = JsonSerializer.Deserialize<rsLogin>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }
                );

                if (result?.id_usuario != null)
                {
                    await SessionStorage.SetAsync("usuarioLogueado", result);

                    await JS.InvokeVoidAsync(
                        "localStorage.setItem",
                        "loginNombre",
                        result.login
                    );

                    loadingDialog?.Close();

                    nav.NavigateTo("/home");
                }
                else
                {
                    loadingDialog?.Close();

                    await dialogS.ShowMessageBox(
                        "Acceso denegado",
                        result?.mensaje ?? "No se pudo identificar al usuario.",
                        "OK"
                    );
                }
            }
            catch (Exception ex)
            {
                loadingDialog?.Close();

                await dialogS.ShowMessageBox(
                    "Error crítico",
                    ex.Message,
                    "Cerrar"
                );
            }
        }



    }
}

window.autenticarSISFRONT = async (usuario, password) => {
    const response = await fetch('/api/Autenticacion/IniciarSesion', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        credentials: 'same-origin',
        body: JSON.stringify({
            user: usuario,
            pass: password
        })
    });

    const body = await response.text();

    return {
        ok: response.ok,
        status: response.status,
        body: body
    };
};
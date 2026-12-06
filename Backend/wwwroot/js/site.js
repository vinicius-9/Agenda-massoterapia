document.querySelectorAll('.olho').forEach(botao => {
    botao.addEventListener('click', () => {
        const campo = botao.parentElement.querySelector('input');
        campo.type = campo.type === 'password' ? 'text' : 'password';
    });
});

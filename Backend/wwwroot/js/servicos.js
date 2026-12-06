const tipo = document.getElementById('tipo');
const duracao = document.getElementById('duracao');
const preco = document.getElementById('preco');

if (tipo) {
    tipo.addEventListener('change', () => {
        const opcao = tipo.selectedOptions[0];
        duracao.value = opcao.dataset.duracao;
        preco.value = opcao.dataset.preco;
    });
}

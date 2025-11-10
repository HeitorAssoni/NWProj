document.querySelector('.form').addEventListener('submit', function (event) {
    // Coletando os dados do formulário
    const nomeCompleto = document.getElementById("nome_completo").value;
    const email = document.getElementById("email").value;
    const senha = document.getElementById("senha").value;
    const dataNasc = document.getElementById("dataNasc").value;
    const telefone = document.getElementById("telefone").value;

    let erro = false; // Flag para verificar se houve erro

    // 1. Verificando se há campos vazios
    if (!nomeCompleto || !email || !senha || !dataNasc || !telefone) {
        Swal.fire({
            icon: 'error',
            title: 'Campos obrigatórios',
            text: 'Todos os campos devem ser preenchidos!',
        });
        erro = true;
    }

    // 2. Validando o formato do email
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (email && !emailRegex.test(email)) {
        Swal.fire({
            icon: 'error',
            title: 'Email inválido',
            text: 'Por favor, insira um email válido!',
        });
        erro = true;
    }

    // 3. Validando o formato do telefone (aceita números apenas)
    const telefoneRegex = /^\d{10,11}$/; // Padrão de 10 ou 11 números
    if (telefone && !telefoneRegex.test(telefone)) {
        Swal.fire({
            icon: 'error',
            title: 'Telefone inválido',
            text: 'O número de telefone deve ter 10 ou 11 dígitos!',
        });
        erro = true;
    }

    // 4. Validando o comprimento da senha (mínimo de 6 caracteres)
    if (senha && senha.length < 6) {
        Swal.fire({
            icon: 'error',
            title: 'Senha fraca',
            text: 'A senha precisa ter pelo menos 6 caracteres!',
        });
        erro = true;
    }

    // Se houve erro, não envia o formulário
    if (erro) {
        event.preventDefault(); // Impede o envio do formulário
    } else {
        // Se não houve erro, mostramos um aviso de sucesso
        Swal.fire({
            icon: 'success',
            title: 'Cadastro realizado com sucesso!',
            text: 'Seu cadastro foi efetuado corretamente. Você pode fazer login agora.',
            timer: 7000, // Exibe o aviso por 7 segundos
            showConfirmButton: false, // Não mostra o botão de confirmação
        }).then(function () {
            // Após 3 segundos (quando o timer termina), redireciona para a página de login
            window.location.href = "/IndexPublicoView"; // Substitua "/login" pelo caminho da página para a qual deseja redirecionar
        });
    }
});

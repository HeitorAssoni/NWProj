// script.js
$(document).ready(function() {
    $(".show-more").click(function() {
        $(this).before(`
            <div class="tip-card">
                <h2><span class="icon">&#128274;</span> Revise as Políticas de Devolução</h2>
                <p>Verifique as políticas de devolução e garantia do vendedor para evitar problemas após a compra.</p>
            </div>
            <div class="tip-card">
                <h2><span class="icon">&#128230;</span> Guarde Comprovantes de Transação</h2>
                <p>Mantenha os comprovantes e mensagens trocadas com o vendedor para qualquer eventualidade.</p>
            </div>
        `);
        $(this).hide();
    });
});

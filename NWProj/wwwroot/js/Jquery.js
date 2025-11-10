$(document).ready(function() {

    

    var charLimit = 100;

    // Função para inicializar o conteúdo
    function initializeContent() {
        $(".descr").each(function() {
            var textDescr = $(this).text().trim();
            if (textDescr.length > charLimit) {
                var initialText = textDescr.substring(0, charLimit);
                var remainingText = textDescr.substring(charLimit);

                $(this).html(initialText + '<span class="more-content" style="display:none;">' + remainingText + '</span>');
            }
        });
    }

    // Função para alternar entre mostrar e ocultar o conteúdo
    window.toggleReadMore = function(button) {
        var moreContent = $(button).prev().find(".more-content");
        if (moreContent.css("display") === "none") {
            moreContent.css("display", "inline");
            $(button).text("Ler menos");
        } else {
            moreContent.css("display", "none");
            $(button).text("Ler mais");
        }
    }
    // Inicializa o conteúdo ao carregar a página
    initializeContent();

});
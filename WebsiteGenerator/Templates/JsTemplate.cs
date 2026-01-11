namespace WebsiteGenerator.Templates;

public static class JsTemplate
{
    public static string BuildJs() =>
@"// Witaj! Tu dodaj swój JavaScript :) 
console.log('Strona wygenerowana przez WebsiteGenerator!');

function setupHelloButton() {
  const btn = document.getElementById('helloBtn');
  if (!btn) return;

  btn.addEventListener('click', () => {
    alert('Hej! To przykładowa akcja z script.js');
  });
}

document.addEventListener('DOMContentLoaded', setupHelloButton);
";
}

// Valida as mensagens de commit no padrão Conventional Commits
// (ex.: "refactor: extract request function"). Usado no hook commit-msg e no CI.
export default {
  extends: ['@commitlint/config-conventional'],
};

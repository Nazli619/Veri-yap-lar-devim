#include <stdio.h>
#include <stdlib.h>
#include <stdbool.h>

#define ALFABE_BOYUTU 26

struct TrieNode
{
    struct TrieNode *cocuklar[ALFABE_BOYUTU];
    bool kelimeBittiMi;
};

struct TrieNode *yeniDugum() {
    struct TrieNode *pNode = (struct TrieNode *)malloc(sizeof(struct TrieNode));
pNode->kelimeBittiMi = false;
for (int i = 0; i < ALFABE_BOYUTU; i++) pNode->cocuklar[i] = NULL;
return pNode;
}

void ekle(struct TrieNode *root, const char* key) {
    struct TrieNode *pCrawl = root;
for (int i = 0; key[i] != '\0'; i++)
{
    int index = key[i] - 'a';
    if (!pCrawl->cocuklar[index]) pCrawl->cocuklar[index] = yeniDugum();
    pCrawl = pCrawl->cocuklar[index];
}
pCrawl->kelimeBittiMi = true;
}